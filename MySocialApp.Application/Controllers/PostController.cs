using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly string _imagePath = "/images";
        private readonly string _videoPath = "/videos";

        public PostController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia")
                .OrderByDescending(p => p.CreatedAt);
            return View(posts);
        }

        public IActionResult Details(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "User,PostMedia");
            if (post == null) return NotFound();
            return View(post);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [RequestSizeLimit(52428800)] // 50 MB limit, adjust as needed
        public async Task<IActionResult> Create(Post post, List<IFormFile> mediaFiles)
        {
            if (!ModelState.IsValid)
                return View(post);

            if (mediaFiles == null || mediaFiles.Count == 0)
            {
                ModelState.AddModelError("", "لطفا حداقل یک فایل عکس یا ویدیو آپلود کنید.");
                return View(post);
            }

            if (mediaFiles.Count > 10)
            {
                ModelState.AddModelError("", "حداکثر ۱۰ فایل مجاز است.");
                return View(post);
            }

            post.CreatedAt = DateTime.Now;
            post.UserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            _unitOfWork.Posts.Insert(post);
            _unitOfWork.Complete();

            // مسیر فیزیکی ریوت وب سایت
            var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var imageFolder = Path.Combine(webRootPath, "images");
            var videoFolder = Path.Combine(webRootPath, "videos");

            // ایجاد پوشه ها در صورت عدم وجود
            if (!Directory.Exists(imageFolder))
                Directory.CreateDirectory(imageFolder);
            if (!Directory.Exists(videoFolder))
                Directory.CreateDirectory(videoFolder);

            foreach (var mediaFile in mediaFiles)
            {
                if (mediaFile.Length > 0)
                {
                    string extension = Path.GetExtension(mediaFile.FileName).ToLower();
                    string fileName = Guid.NewGuid().ToString() + extension;
                    string savePath;
                    string relativePath;

                    // تعیین مسیر ذخیره بر اساس نوع فایل
                    if (mediaFile.ContentType.StartsWith("image"))
                    {
                        savePath = Path.Combine(imageFolder, fileName);
                        relativePath = $"{_imagePath}/{fileName}";
                    }
                    else if (mediaFile.ContentType.StartsWith("video"))
                    {
                        savePath = Path.Combine(videoFolder, fileName);
                        relativePath = $"{_videoPath}/{fileName}";
                    }
                    else
                    {
                        // اگر نوع فایل غیرمجاز بود، ادامه می دهیم بدون ذخیره
                        continue;
                    }

                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await mediaFile.CopyToAsync(stream);
                    }

                    _unitOfWork.PostMedias.Insert(new PostMedium
                    {
                        PostId = post.Id,
                        MediaUrl = relativePath,
                        MediaType = mediaFile.ContentType.StartsWith("image") ? "image" : "video"
                    });
                }
            }

            _unitOfWork.Complete();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "PostMedia");
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost]
        [RequestSizeLimit(52428800)] // 50 MB limit
        public async Task<IActionResult> Edit(int id, Post updatedPost, List<IFormFile>? newMediaFiles, List<int>? deleteMediaIds)
        {
            if (!ModelState.IsValid)
                return View(updatedPost);

            var post = _unitOfWork.Posts.Get(id, "PostMedia");
            if (post == null) return NotFound();

            post.Caption = updatedPost.Caption;

            // حذف مدیاهای انتخاب شده جهت حذف
            if (deleteMediaIds != null && deleteMediaIds.Any())
            {
                foreach (var mediaId in deleteMediaIds)
                {
                    var media = post.PostMedia.FirstOrDefault(m => m.Id == mediaId);
                    if (media != null)
                    {
                        var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", media.MediaUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(fullFilePath))
                            System.IO.File.Delete(fullFilePath);
                        _unitOfWork.PostMedias.Delete(media);
                    }
                }
            }

            // افزودن فایل های جدید
            if (newMediaFiles != null && newMediaFiles.Count > 0)
            {
                // محدودیت کل مدیاهای پست به حداکثر 10
                int currentCount = post.PostMedia.Count - (deleteMediaIds?.Count ?? 0);
                if (currentCount + newMediaFiles.Count > 10)
                {
                    ModelState.AddModelError("", "مجموع مدیاهای پست نباید بیشتر از ۱۰ باشد.");
                    return View(post);
                }

                var webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var imageFolder = Path.Combine(webRootPath, "images");
                var videoFolder = Path.Combine(webRootPath, "videos");

                if (!Directory.Exists(imageFolder))
                    Directory.CreateDirectory(imageFolder);
                if (!Directory.Exists(videoFolder))
                    Directory.CreateDirectory(videoFolder);

                foreach (var mediaFile in newMediaFiles)
                {
                    if (mediaFile.Length > 0)
                    {
                        string extension = Path.GetExtension(mediaFile.FileName).ToLower();
                        string fileName = Guid.NewGuid().ToString() + extension;
                        string savePath;
                        string relativePath;

                        if (mediaFile.ContentType.StartsWith("image"))
                        {
                            savePath = Path.Combine(imageFolder, fileName);
                            relativePath = $"{_imagePath}/{fileName}";
                        }
                        else if (mediaFile.ContentType.StartsWith("video"))
                        {
                            savePath = Path.Combine(videoFolder, fileName);
                            relativePath = $"{_videoPath}/{fileName}";
                        }
                        else
                        {
                            continue;
                        }

                        using (var stream = new FileStream(savePath, FileMode.Create))
                        {
                            await mediaFile.CopyToAsync(stream);
                        }

                        _unitOfWork.PostMedias.Insert(new PostMedium
                        {
                            PostId = post.Id,
                            MediaUrl = relativePath,
                            MediaType = mediaFile.ContentType.StartsWith("image") ? "image" : "video"
                        });
                    }
                }
            }

            _unitOfWork.Posts.Update(post);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "User,PostMedia");
            if (post == null) return NotFound();
            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "PostMedia");
            if (post == null) return NotFound();

            foreach (var media in post.PostMedia.ToList())
            {
                var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", media.MediaUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(fullFilePath))
                    System.IO.File.Delete(fullFilePath);
                _unitOfWork.PostMedias.Delete(media);
            }

            _unitOfWork.Posts.Delete(post);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult PostList()
        {
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia,Likes")
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return PartialView("~/Views/Shared/_PostList.cshtml", posts);
        }
    }
}

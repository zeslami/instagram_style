using Microsoft.AspNetCore.Authorization;
<<<<<<< HEAD
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

namespace MySocialApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly UnitOfWork _unitOfWork;
<<<<<<< HEAD
=======
        private readonly string _imagePath = "/images";
        private readonly string _videoPath = "/videos";
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

        public PostController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var posts = _unitOfWork.Posts
<<<<<<< HEAD
                .GetAll(includeProperties: "User,PostMedia,Likes,Comments,Comments.User")
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

=======
                .GetAll(includeProperties: "User,PostMedia")
                .OrderByDescending(p => p.CreatedAt);
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            return View(posts);
        }

        public IActionResult Details(int id)
        {
<<<<<<< HEAD
            var post = _unitOfWork.Posts.Get(
                id,
                "User,PostMedia,Likes,Comments,Comments.User"
            );
            if (post == null) return NotFound();

=======
            var post = _unitOfWork.Posts.Get(id, "User,PostMedia");
            if (post == null) return NotFound();
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            return View(post);
        }

        public IActionResult Create()
        {
<<<<<<< HEAD
            // پر کردن لیست فالورها برای نمایش در فرم
            ViewBag.Followers = _unitOfWork.Users.GetAll().ToList();
             return RedirectToAction(nameof(Index)); ;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Post post, List<string> mediaUrls, List<int> taggedUserIds)
        {
            ViewBag.Followers = _unitOfWork.Users.GetAll();

            // اعتبارسنجی: باید حداقل یک URL معتبر باشه
            var validUrls = mediaUrls?
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .ToList() ?? new List<string>();

            if (!validUrls.Any())
            {
                ModelState.AddModelError("", "حداقل یک لینک عکس یا ویدیو لازم است.");
                return View(post);
            }

            // گرفتن کاربر جاری
            var currentUser = _unitOfWork.Users
                .GetAll()
                .FirstOrDefault(u => u.Username == User.Identity.Name);

            if (currentUser == null)
            {
                ModelState.AddModelError("", "کاربر جاری یافت نشد.");
                return View(post);
            }

            post.UserId = currentUser.Id;
            post.CreatedAt = DateTime.UtcNow;
            _unitOfWork.Posts.Insert(post);

            // ذخیره رسانه‌ها
            foreach (var mediaUrl in validUrls)
            {
                var mediaType = mediaUrl.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) ||
                                mediaUrl.Contains("aparat.com") ? "video" : "image";

                _unitOfWork.PostMedias.Insert(new PostMedium
                {
                    Post = post,
                    MediaUrl = mediaUrl,
                    MediaType = mediaType,
                    MediaData =  new byte[0]
                    // چون URL هست، داده باینری نداریم
                });
            }

            // ذخیره تگ‌ها
            foreach (var taggedUserId in taggedUserIds ?? new List<int>())
            {
                _unitOfWork.Tags.Insert(new Tag
                {
                    Post = post,
                    TaggedUserId = taggedUserId
                });
            }

            _unitOfWork.Complete();
            
            return RedirectToAction("Index");
        }


       
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

        public IActionResult Delete(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "User,PostMedia");
            if (post == null) return NotFound();
<<<<<<< HEAD

=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var post = _unitOfWork.Posts.Get(id, "PostMedia");
            if (post == null) return NotFound();

            foreach (var media in post.PostMedia.ToList())
<<<<<<< HEAD
                _unitOfWork.PostMedias.Delete(media);
=======
            {
                var fullFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", media.MediaUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(fullFilePath))
                    System.IO.File.Delete(fullFilePath);
                _unitOfWork.PostMedias.Delete(media);
            }
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

            _unitOfWork.Posts.Delete(post);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult PostList()
        {
            var posts = _unitOfWork.Posts
<<<<<<< HEAD
                .GetAll(includeProperties: "User,PostMedia,Likes,Comments,Comments.User")
=======
                .GetAll(includeProperties: "User,PostMedia,Likes")
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return PartialView("~/Views/Shared/_PostList.cshtml", posts);
        }
<<<<<<< HEAD





=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    }
}

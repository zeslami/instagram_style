using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public PostController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia,Likes,Comments,Comments.User")
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(posts);
        }

        public IActionResult Details(int id)
        {
            var post = _unitOfWork.Posts.Get(
                id,
                "User,PostMedia,Likes,Comments,Comments.User"
            );
            if (post == null) return NotFound();

            return View(post);
        }

        public IActionResult Create()
        {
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
                _unitOfWork.PostMedias.Delete(media);

            _unitOfWork.Posts.Delete(post);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        public IActionResult PostList()
        {
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia,Likes,Comments,Comments.User")
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return PartialView("~/Views/Shared/_PostList.cshtml", posts);
        }





    }
}

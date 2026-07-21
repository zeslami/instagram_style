<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
=======
﻿using Microsoft.AspNetCore.Mvc;
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Linq;
using System.Security.Claims;
<<<<<<< HEAD

namespace MySocialApp.Controllers
{
    [Authorize]
=======
using System.Threading.Tasks;

namespace MySocialApp.Controllers
{
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    public class LikeController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public LikeController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult ToggleLike(int postId)
        {
<<<<<<< HEAD
            // [Authorize] این کار رو انجام میده، ولی برای اطمینان:
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
                return Unauthorized();

            var post = _unitOfWork.Posts.Get(postId, "User");
            if (post == null)
                return NotFound();

            // صاحب پست همیشه می‌تونه لایک بزنه
            // بقیه باید فالوور تأییدشده باشن یا پست عمومی باشه
            bool canLike = post.UserId == userId
                || post.User.IsPublic
                || _unitOfWork.FollowRequests
                    .GetAll(fr =>
                        (fr.SenderId == userId && fr.ReceiverId == post.UserId
                         || fr.ReceiverId == userId && fr.SenderId == post.UserId)
                        && fr.Status == "Accepted")
                    .Any();

            if (!canLike)
                return Forbid();
=======
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

            var existingLike = _unitOfWork.Likes
                .GetAll(l => l.UserId == userId && l.PostId == postId)
                .FirstOrDefault();

            bool isLiked;
<<<<<<< HEAD

            if (existingLike != null)
            {
                // لایک وجود داشت → حذفش کن
=======
            if (existingLike != null)
            {
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
                _unitOfWork.Likes.Delete(existingLike);
                isLiked = false;
            }
            else
            {
<<<<<<< HEAD
                // لایک نبود → اضافه کن
                _unitOfWork.Likes.Insert(new Like
                {
                    UserId = userId,
                    PostId = postId,
                    LikedAt = DateTime.UtcNow
                });

                // فقط به صاحب پست نوتیف بده (نه به خودش)
                if (post.UserId != userId)
                {
                    // جلوگیری از نوتیف تکراری
                    bool alreadyNotified = _unitOfWork.Notifications
                        .GetAll(n =>
                            n.UserId == post.UserId &&
                            n.ActorId == userId &&
                            n.Type == "Like" &&
                            n.EntityId == postId)
                        .Any();

                    if (!alreadyNotified)
                    {
                        _unitOfWork.Notifications.Insert(new Notification
                        {
                            UserId = post.UserId,        // دریافت‌کننده نوتیف (صاحب پست)
                            ActorId = userId,            // کسی که لایک زده
                            Type = "Like",
                            EntityId = postId,           // شناسه پست مربوطه
                            Message = "liked your post.",
                            IsRead = false,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

=======
                var like = new Like
                {
                    UserId = userId,
                    PostId = postId,
                    LikedAt = DateTime.Now
                };
                _unitOfWork.Likes.Insert(like);
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
                isLiked = true;
            }

            _unitOfWork.Complete();
<<<<<<< HEAD

            var likeCount = _unitOfWork.Likes
                .GetAll(l => l.PostId == postId)
                .Count();

            return Json(new { isLiked, likeCount });
        }
    }
}
=======
            var likeCount = _unitOfWork.Likes.GetAll(l => l.PostId == postId).Count();

            // خروجی JSON به جای ریدایرکت
            return Json(new { isLiked, likeCount });
        }

    }
}
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

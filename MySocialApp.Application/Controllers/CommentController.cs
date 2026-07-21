<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Linq;
=======
﻿using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
using System.Security.Claims;

namespace MySocialApp.Controllers
{
<<<<<<< HEAD
    [Authorize]
=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    public class CommentController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public CommentController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

<<<<<<< HEAD
        [IgnoreAntiforgeryToken]
        [HttpPost]
        public IActionResult AddComment(int postId, string content, int? parentCommentId)
        {
            // بررسی لاگین بودن کاربر
            if (!User.Identity.IsAuthenticated || string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                return Unauthorized();

=======
        [HttpPost]
        public IActionResult AddComment(int postId, string content, int? parentCommentId)
        {
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            if (string.IsNullOrWhiteSpace(content))
                return Json(new { success = false, message = "متن کامنت خالی است" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

<<<<<<< HEAD
            var post = _unitOfWork.Posts.Get(postId);
            if (post == null)
                return NotFound();

            // بررسی مجوز کامنت بر اساس حریم خصوصی
            bool canComment = post.UserId == userId ||
                _unitOfWork.FollowRequests
                    .GetAll((FollowRequest fr) => fr.SenderId == userId &&
                                                  fr.ReceiverId == post.UserId &&
                                                  fr.Status == "Accepted")
                    .Any();

            if (!canComment)
                return Forbid();

            // ایجاد کامنت جدید با نام درست فیلدها
=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            var comment = new Comment
            {
                PostId = postId,
                UserId = userId,
                CommentText = content,
                ParentCommentId = parentCommentId,
                CreatedAt = DateTime.Now
            };

            _unitOfWork.Comments.Insert(comment);
            _unitOfWork.Complete();

            var userName = _unitOfWork.Users.Get(userId)?.FullName ?? "کاربر";

<<<<<<< HEAD
            // خروجی JSON برای بروز رسانی UI در فرانت
            return Json(new
            {
                success = true,
                commentId = comment.Id,
                userName,
                userImage = _unitOfWork.Users.Get(userId)?.ProfileImage != null
? $"data:image/png;base64,{Convert.ToBase64String(_unitOfWork.Users.Get(userId).ProfileImage)}"
: "/images/default-profile.png",

                content,
                createdAt = comment.CreatedAt?.ToString("yyyy/MM/dd HH:mm") ?? "",
                parentCommentId
            });

        }
=======
            // خروجی JSON برای آپدیت زنده UI
            return Json(new
            {
                success = true,
                userName,
                content,
                createdAt = comment.CreatedAt?.ToString("yyyy/MM/dd HH:mm") ?? ""
            });
        }



>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    }
}

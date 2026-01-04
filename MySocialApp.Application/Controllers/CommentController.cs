using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Security.Claims;

namespace MySocialApp.Controllers
{
    public class CommentController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public CommentController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult AddComment(int postId, string content, int? parentCommentId)
        {
            if (string.IsNullOrWhiteSpace(content))
                return Json(new { success = false, message = "متن کامنت خالی است" });

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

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

            // خروجی JSON برای آپدیت زنده UI
            return Json(new
            {
                success = true,
                userName,
                content,
                createdAt = comment.CreatedAt?.ToString("yyyy/MM/dd HH:mm") ?? ""
            });
        }



    }
}

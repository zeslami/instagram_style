using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MySocialApp.Controllers
{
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
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var existingLike = _unitOfWork.Likes
                .GetAll(l => l.UserId == userId && l.PostId == postId)
                .FirstOrDefault();

            bool isLiked;
            if (existingLike != null)
            {
                _unitOfWork.Likes.Delete(existingLike);
                isLiked = false;
            }
            else
            {
                var like = new Like
                {
                    UserId = userId,
                    PostId = postId,
                    LikedAt = DateTime.Now
                };
                _unitOfWork.Likes.Insert(like);
                isLiked = true;
            }

            _unitOfWork.Complete();
            var likeCount = _unitOfWork.Likes.GetAll(l => l.PostId == postId).Count();

            // خروجی JSON به جای ریدایرکت
            return Json(new { isLiked, likeCount });
        }

    }
}

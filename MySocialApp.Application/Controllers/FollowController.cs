using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Linq;
using System.Security.Claims;

namespace MySocialApp.Controllers
{
    public class FollowController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public FollowController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult FollowUser(int targetUserId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var existingRequest = _unitOfWork.FollowRequests
                .GetAll(fr => fr.SenderId == userId && fr.ReceiverId == targetUserId)
                .FirstOrDefault();

            if (existingRequest == null)
            {
                var followRequest = new FollowRequest
                {
                    SenderId = userId,
                    ReceiverId = targetUserId,
                    Status = "Accepted",
                    RequestedAt = DateTime.Now
                };

                _unitOfWork.FollowRequests.Insert(followRequest);
                _unitOfWork.Complete();
            }

            return RedirectToAction("Details", "Profile", new { id = targetUserId });
        }

        [HttpPost]
        public IActionResult UnfollowUser(int targetUserId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var followRequest = _unitOfWork.FollowRequests
                .GetAll(fr => fr.SenderId == userId && fr.ReceiverId == targetUserId)
                .FirstOrDefault();

            if (followRequest != null)
            {
                _unitOfWork.FollowRequests.Delete(followRequest);
                _unitOfWork.Complete();
            }

            return RedirectToAction("Details", "Profile", new { id = targetUserId });
        }
    }
}

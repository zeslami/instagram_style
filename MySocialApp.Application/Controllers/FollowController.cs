using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System;
using System.Linq;
using System.Security.Claims;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class FollowController : Controller
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public FollowController(UnitOfWork unitOfWork, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }


        [HttpPost]
        public IActionResult FollowUser(int targetUserId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var targetUser = _context.Users.FirstOrDefault(u => u.Id == targetUserId);
            if (targetUser == null)
                return NotFound();

            var existing = _context.FollowRequests
                .FirstOrDefault(fr => fr.SenderId == userId && fr.ReceiverId == targetUserId);

            if (existing != null)
                return RedirectToAction("Details", "Profile",
                    new { username = targetUser.Username });

            var fr = new FollowRequest
            {
                SenderId = userId,
                ReceiverId = targetUserId,
                Status = targetUser.IsPublic ? "Accepted" : "Pending",
                RequestedAt = DateTime.Now
            };

            _context.FollowRequests.Add(fr);
            _context.SaveChanges();

            return RedirectToAction("Details", "Profile",
                new { username = targetUser.Username });
        }


        [HttpPost]
        public IActionResult UnfollowUser(int targetUserId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var fr = _unitOfWork.FollowRequests
                .GetAll(f => f.SenderId == userId && f.ReceiverId == targetUserId)
                .FirstOrDefault();

            if (fr != null)
            {
                _unitOfWork.FollowRequests.Delete(fr);
                _unitOfWork.Complete();
            }

            var user = _unitOfWork.Users.Get(targetUserId);

            return RedirectToAction("Details", "Profile",
                new { username = user.Username });
        }

        public IActionResult FollowRequests()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var requests = _unitOfWork.FollowRequests
                .GetAll(includeProperties: "Sender")
                .Where(fr => fr.ReceiverId == userId && fr.Status == "Pending")
                .ToList();

            return View("Notifications", requests);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var fr = _unitOfWork.FollowRequests.Get(id);
            if (fr == null) return NotFound();

            fr.Status = "Accepted";

            _unitOfWork.FollowRequests.Update(fr);
            _unitOfWork.Complete();

            return RedirectToAction("Index", "Notifications");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            var fr = _unitOfWork.FollowRequests.Get(id);
            if (fr == null) return NotFound();

            fr.Status = "Rejected";

            _unitOfWork.FollowRequests.Update(fr);
            _unitOfWork.Complete();

            return RedirectToAction("Index", "Notifications");
        }

        [HttpPost]
        public IActionResult CancelFollowRequest(int targetUserId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var fr = _unitOfWork.FollowRequests
                .GetAll(fr => fr.SenderId == userId &&
                              fr.ReceiverId == targetUserId &&
                              fr.Status == "Pending")
                .FirstOrDefault();

            if (fr != null)
            {
                _unitOfWork.FollowRequests.Delete(fr);
                _unitOfWork.Complete();
            }

            var user = _unitOfWork.Users.Get(targetUserId);

            return RedirectToAction("Details", "Profile",
                new { username = user.Username });
        }
    }
}

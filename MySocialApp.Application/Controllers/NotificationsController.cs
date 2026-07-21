using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
using System.Linq; // این را حتما اضافه کنید

namespace MySocialApp.Controllers
{
    [Authorize]
    public class NotificationsController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public NotificationsController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        [HttpGet]
        public IActionResult Index()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr)) return Challenge();
            int currentUserId = int.Parse(userIdStr);

            var notifications = _unitOfWork.Notifications
                .GetAll(n => n.UserId == currentUserId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            return View(notifications);
        }


        // اگر می‌خواهید خوانده‌شدن هم داشته باشید:
        [HttpPost]
        public IActionResult MarkAllRead()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            int currentUserId = int.Parse(userIdStr);

            var notifications = _unitOfWork.Notifications
                .GetAll(n => n.UserId == currentUserId)
                .ToList();

            foreach (var n in notifications)
            {
                // اگر فیلد IsRead دارید
                // n.IsRead = true;
                _unitOfWork.Notifications.Update(n);
            }

            _unitOfWork.Complete();
            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        public IActionResult Approve(int id)
        {
            // بجای GetById از این کد استفاده کنید:
            var request = _unitOfWork.FollowRequests
                .GetAll(fr => fr.Id == id)
                .FirstOrDefault();

            if (request != null)
            {
                request.Status = "Accepted";
                _unitOfWork.Complete();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            // بجای GetById از این کد استفاده کنید:
            var request = _unitOfWork.FollowRequests
                .GetAll(fr => fr.Id == id)
                .FirstOrDefault();

            if (request != null)
            {
                _unitOfWork.FollowRequests.Delete(request);
                _unitOfWork.Complete();
            }
            return RedirectToAction("Index");
        }
    }
}

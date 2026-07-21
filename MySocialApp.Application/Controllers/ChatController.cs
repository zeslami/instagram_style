using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
using System.Linq;
using System;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public ChatController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index(int? userId)
        {
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // لیست کاربران
            var users = _unitOfWork.Users
                .GetAll(u => u.Id != currentUserId)
                .ToList();

            ViewBag.Users = users;

            List<Message> messages = new List<Message>();

            if (userId != null)
            {
                messages = _unitOfWork.ChatMessages
                    .GetAll(m =>
                        (m.SenderId == currentUserId && m.ReceiverId == userId) ||
                        (m.SenderId == userId && m.ReceiverId == currentUserId),
                        includeProperties: "Sender,Receiver")
                    .OrderBy(m => m.SentAt)
                    .ToList();

                ViewBag.ActiveUser = users.FirstOrDefault(u => u.Id == userId);
            }

            return View(messages);   // ✅ باید Message بفرستد
        }




        public IActionResult Conversation(int userId)
        {
            int currentUser = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var messages = _unitOfWork.ChatMessages
                .GetAll(m =>
                    (m.SenderId == currentUser && m.ReceiverId == userId) ||
                    (m.SenderId == userId && m.ReceiverId == currentUser))
                .OrderBy(m => m.SentAt)
                .ToList();

            ViewBag.TargetUser = _unitOfWork.Users.Get(userId);

            return View(messages);
        }


        [HttpPost]
        public IActionResult Send(int receiverId, string message)
        {
            int senderId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (!string.IsNullOrWhiteSpace(message))
            {
                var msg = new Message
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    TextMessage = message,
                    SentAt = DateTime.Now
                };

                _unitOfWork.ChatMessages.Insert(msg);
                _unitOfWork.Complete();
            }

            return RedirectToAction("Index", new { userId = receiverId });
        }

    }
}

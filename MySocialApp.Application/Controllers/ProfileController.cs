using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;

namespace MySocialApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public ProfileController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Edit()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = _unitOfWork.Users.Get(userId);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(IFormFile? profileImage, string fullName, string bio)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = _unitOfWork.Users.Get(userId);
            if (user == null) return NotFound();

            if (profileImage != null && profileImage.Length > 0)
            {
                using var ms = new MemoryStream();
                profileImage.CopyTo(ms);
                user.ProfileImage = ms.ToArray();
            }

            user.FullName = fullName;
            user.Bio = bio;

            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return RedirectToAction("Details", new { id = user.Id });
        }
    }
}

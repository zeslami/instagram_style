using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
<<<<<<< HEAD
using Microsoft.EntityFrameworkCore;
=======
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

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
<<<<<<< HEAD
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var user = _unitOfWork.Users.Get(currentUserId);
=======
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var user = _unitOfWork.Users.Get(userId);
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
<<<<<<< HEAD
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User updatedUser, IFormFile? ProfileImageFile)
        {
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var user = _unitOfWork.Users.Get(currentUserId);
            if (user == null) return NotFound();

            user.FullName = updatedUser.FullName;
            user.Bio = updatedUser.Bio;

            if (ProfileImageFile != null && ProfileImageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                ProfileImageFile.CopyTo(ms);
                user.ProfileImage = ms.ToArray();
            }

            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return RedirectToAction("Details", new { username = user.Username });
          
        }


        [HttpGet]
        
        public IActionResult Details(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("Username is required");

            // گرفتن اطلاعات کاربر
            var user = _unitOfWork.Users.GetAll()
                .FirstOrDefault(u => u.Username == username);

            if (user == null) return NotFound();

            user.FollowRequestReceivers ??= new List<FollowRequest>();
            user.FollowRequestSenders ??= new List<FollowRequest>();
            user.Posts ??= new List<Post>();

            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            // گرفتن پست‌ها به همراه همه ارتباطات
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia,Likes")
                .Where(p => p.UserId == user.Id)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            // ارسال داده به View
            ViewBag.Posts = posts;
            ViewBag.IsOwner = currentUserId == user.Id;
            ViewBag.IsFollowing = _unitOfWork.FollowRequests
                .GetAll()
                .Any(f => f.SenderId == currentUserId && f.ReceiverId == user.Id &&
              f.Status == "Accepted");

            ViewBag.IsPending = _unitOfWork.FollowRequests
                .GetAll()
                .Any(f => f.SenderId == currentUserId &&
                          f.ReceiverId == user.Id &&
                          f.Status == "Pending");

            ViewBag.FollowersCount = user.FollowRequestReceivers.Count;
            ViewBag.FollowingCount = user.FollowRequestSenders.Count;

            return View("Details", user);
        }

        [HttpGet]
        public IActionResult Followers(int id)
        {
            var followers = _unitOfWork.FollowRequests
                .GetAll(includeProperties: "Sender") // لود کاربرهای فرستنده
                .Where(fr => fr.ReceiverId == id && fr.Status == "Accepted" && fr.Sender != null)
                .Select(fr => fr.Sender)
                .ToList();

            return View(followers);
        }

        [HttpGet]
        public IActionResult Following(int id)
        {
            var following = _unitOfWork.FollowRequests
                .GetAll(includeProperties: "Receiver") // لود کاربرهای گیرنده
                .Where(fr => fr.SenderId == id && fr.Status == "Accepted" && fr.Receiver != null)
                .Select(fr => fr.Receiver)
                .ToList();

            return View(following);
        }



        [HttpGet]
        public IActionResult Index(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var currentUser = _unitOfWork.Users.Get(currentUserId);
                if (currentUser == null) return NotFound();

                return RedirectToAction("Details", new { username = currentUser.Username });
            }

            return RedirectToAction("Details", new { username });
        }



    }


=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
}

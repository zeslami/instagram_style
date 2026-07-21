using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MySocialApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public AccountController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string email, string password, string fullName, string bio, IFormFile profileImage)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username, email and password are required.");
                return View();
            }

            if (_unitOfWork.Users.GetAll(u => u.Username == username).Any())
            {
                ModelState.AddModelError("", "Username already exists.");
                return View();
            }

            if (_unitOfWork.Users.GetAll(u => u.Email == email).Any())
            {
                ModelState.AddModelError("", "Email already exists.");
                return View();
            }

            byte[] imageData = null;

            if (profileImage != null && profileImage.Length > 0)
            {
                using var ms = new MemoryStream();
                profileImage.CopyTo(ms);
                imageData = ms.ToArray();
            }

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Bio = bio,
                ProfileImage = imageData
            };

            _unitOfWork.Users.Insert(user);
            _unitOfWork.Complete();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string usernameOrEmail, string password)
        {
            var hashed = HashPassword(password);

            var user = _unitOfWork.Users
                .GetAll(u =>
                    (u.Username == usernameOrEmail ||
                     u.Email == usernameOrEmail) &&
                     u.PasswordHash == hashed)
                .FirstOrDefault();

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid login.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username)
            };

            var identity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}

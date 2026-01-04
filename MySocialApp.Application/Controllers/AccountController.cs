using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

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
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string username, string email, string password, string fullName, string bio, IFormFile profileImage)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "Username, email and password are required.");
                return View();
            }

            // چک یکتایی یوزرنیم و ایمیل
            if (_unitOfWork.Users.GetAll(u => u.Username == username).Any())
            {
                ModelState.AddModelError("", "Username is already taken.");
                return View();
            }
            if (_unitOfWork.Users.GetAll(u => u.Email == email).Any())
            {
                ModelState.AddModelError("", "Email is already registered.");
                return View();
            }

            // ذخیره تصویر پروفایل
            byte[] imageData = null;
            if (profileImage != null && profileImage.Length > 0)
            {
                var allowedExt = new[] { ".jpg", ".jpeg", ".png" };
                var ext = Path.GetExtension(profileImage.FileName).ToLower();
                if (!allowedExt.Contains(ext))
                {
                    ModelState.AddModelError("", "Only JPG, JPEG, PNG formats are allowed.");
                    return View();
                }

                using (var ms = new MemoryStream())
                {
                    profileImage.CopyTo(ms);
                    imageData = ms.ToArray();
                }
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
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string usernameOrEmail, string password)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Username/Email and password are required.");
                return View();
            }

            var hashedPassword = HashPassword(password);

            var user = _unitOfWork.Users
                .GetAll(u =>
                    (u.Email == usernameOrEmail || u.Username == usernameOrEmail)
                    && u.PasswordHash == hashedPassword)
                .FirstOrDefault();

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username/email or password.");
                return View();
            }

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim("FullName", user.FullName ?? "")
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity)
            );

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}

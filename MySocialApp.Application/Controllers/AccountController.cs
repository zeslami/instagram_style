using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
<<<<<<< HEAD
=======
using System.Linq;
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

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
<<<<<<< HEAD
        public IActionResult Register()
        {
            return View();
        }
=======
        public IActionResult Register() => View();
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

        [HttpPost]
        public IActionResult Register(string username, string email, string password, string fullName, string bio, IFormFile profileImage)
        {
<<<<<<< HEAD
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
=======
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            {
                ModelState.AddModelError("", "Username, email and password are required.");
                return View();
            }

<<<<<<< HEAD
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
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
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
<<<<<<< HEAD
        public IActionResult Login()
        {
            return View();
        }
=======
        public IActionResult Login() => View();
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

        [HttpPost]
        public async Task<IActionResult> Login(string usernameOrEmail, string password)
        {
<<<<<<< HEAD
            var hashed = HashPassword(password);

            var user = _unitOfWork.Users
                .GetAll(u =>
                    (u.Username == usernameOrEmail ||
                     u.Email == usernameOrEmail) &&
                     u.PasswordHash == hashed)
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
                .FirstOrDefault();

            if (user == null)
            {
<<<<<<< HEAD
                ModelState.AddModelError("", "Invalid login.");
=======
                ModelState.AddModelError("", "Invalid username/email or password.");
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
                return View();
            }

            var claims = new List<Claim>
<<<<<<< HEAD
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.Username)
            };

            var identity = new ClaimsIdentity(claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
=======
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
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
<<<<<<< HEAD
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

=======
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
<<<<<<< HEAD
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
=======
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
        }
    }
}

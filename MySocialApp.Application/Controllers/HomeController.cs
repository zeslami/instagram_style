<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySocialApp.Application.Models;
using MySocialApp.DataLayer;
using MySocialApp.DataLayer.Model;
using System.Diagnostics;
using System.Security.Claims;


namespace MySocialApp.Controllers
{
    [Authorize]


    public class PostViewModel
    {
        public int Id { get; set; }
        public string Caption { get; set; }
        public List<PostMedium> Media { get; set; }
        public int LikeCount { get; set; }
        public bool HasUserLiked { get; set; }
    }

    public class HomeController : Controller
    {
        private readonly UnitOfWork _unitOfWork;
        private readonly ILogger<HomeController> _logger;

        public HomeController(UnitOfWork unitOfWork, ILogger<HomeController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        [Authorize]
        public IActionResult Index(int page = 1)
        {
            int pageSize = 10;

            var posts = _unitOfWork.Posts
            .GetAll(includeProperties: "User,PostMedia,Likes")
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

            return View(posts);
        }



        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult NotificationsStub() => RedirectToAction("Index", "Notifications");


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [HttpGet]
        public IActionResult SearchUsers(string query = "")
        {
            var allUsers = _unitOfWork.Users
                .GetAll(u => string.IsNullOrEmpty(query) || u.Username.Contains(query))
                .Select(u => new
                {
                    u.Id,
                    Name = u.Username,
                    ProfileImage = u.ProfileImage != null
                        ? $"data:image/png;base64,{Convert.ToBase64String(u.ProfileImage)}"
                        : "/images/default-profile.png"
                })
                .Take(20)
                .ToList();

            return Json(allUsers);
        }



=======
using Microsoft.AspNetCore.Mvc;
using MySocialApp.Application.Models;
using MySocialApp.DataLayer;
using System.Diagnostics;

public class HomeController : Controller
{
    private readonly UnitOfWork _unitOfWork;
    private readonly ILogger<HomeController> _logger;

    public HomeController(UnitOfWork unitOfWork, ILogger<HomeController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var posts = _unitOfWork.Posts
            .GetAll(includeProperties: "User,PostMedia,Likes,Tags.TaggedUser")
            .OrderByDescending(p => p.CreatedAt)
            .ToList();

        return View(posts);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Notifications()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
>>>>>>> b6a3cbe2c57adbcc221a7759c1533593a11f6ee6
    }
}


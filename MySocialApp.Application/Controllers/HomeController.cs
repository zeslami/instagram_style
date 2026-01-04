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
    }
}


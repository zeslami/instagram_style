using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySocialApp.DataLayer;

namespace MySocialApp.Controllers
{

    [Authorize]
    public class ExploreController : Controller
    {
        private readonly UnitOfWork _unitOfWork;

        public ExploreController(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var posts = _unitOfWork.Posts
                .GetAll(includeProperties: "User,PostMedia,Likes")
                .Where(p => p.User.IsPublic == true)
                .OrderByDescending(p => p.Likes.Count)
                .Take(50)
                .ToList();

            return View(posts);
        }
    }
}
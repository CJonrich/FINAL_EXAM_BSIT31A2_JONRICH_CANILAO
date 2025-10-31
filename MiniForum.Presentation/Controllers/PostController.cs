using Microsoft.AspNetCore.Mvc;
using MiniForum.Infrastructure.Entities;
using MiniForum.Service.Interfaces;

namespace MiniForum.Presentation.Controllers
{
    public class PostController : Controller
    {
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;

        public PostController(IPostService postService, ICommentService commentService)
        {
            _postService = postService;
            _commentService = commentService;
        }

        public IActionResult Index()
        {
            var posts = _postService.GetAll();
            return View(posts);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Post post)
        {
            post.UserId = 1; // Example user
            _postService.Add(post);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var post = _postService.GetById(id);
            if (post == null) return NotFound();
            return View(post);
        }

        public IActionResult Delete(int id)
        {
            // moderator check
            string currentRole = "Moderator"; 
            if (currentRole != "Moderator")
                return Unauthorized();

            _postService.Delete(id);
            return RedirectToAction(nameof(Index));
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using MiniForum.Infrastructure.Entities;
using MiniForum.Service.Interfaces;

namespace MiniForum.Presentation.Controllers
{
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public IActionResult Add(Comment comment)
        {
            // ✅ Get logged-in user ID from session
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                // If not logged in, redirect to login page
                return RedirectToAction("Login", "Account");
            }

            // ✅ Assign the logged-in user
            comment.UserId = userId.Value;

            _commentService.Add(comment);

            return RedirectToAction("Details", "Post", new { id = comment.PostId });
        }

        public IActionResult Delete(int id, int postId)
        {
            _commentService.Delete(id);
            return RedirectToAction("Details", "Post", new { id = postId });
        }
    }
}

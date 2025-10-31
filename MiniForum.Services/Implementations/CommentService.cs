using MiniForum.Infrastructure;
using MiniForum.Infrastructure.Entities;
using MiniForum.Service.Interfaces;

namespace MiniForum.Service.Implementations
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _context;
        public CommentService(AppDbContext context) => _context = context;

        public IEnumerable<Comment> GetByPostId(int postId)
            => _context.Comments.Where(c => c.PostId == postId).ToList();

        public void Add(Comment comment)
        {
            _context.Comments.Add(comment);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var comment = _context.Comments.Find(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                _context.SaveChanges();
            }
        }
    }
}

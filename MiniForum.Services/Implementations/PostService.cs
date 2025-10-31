using MiniForum.Infrastructure;
using MiniForum.Infrastructure.Entities;
using MiniForum.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MiniForum.Service.Implementations
{
    public class PostService : IPostService
    {
        private readonly AppDbContext _context;
        public PostService(AppDbContext context) => _context = context;

        public IEnumerable<Post> GetAll()
            => _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User) // ✅ load commenter info
                .ToList();

        public Post? GetById(int id)
            => _context.Posts
                .Include(p => p.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User) // ✅ load commenter info
                .FirstOrDefault(p => p.Id == id);

        public void Add(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var post = _context.Posts.Find(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                _context.SaveChanges();
            }
        }
    }
}

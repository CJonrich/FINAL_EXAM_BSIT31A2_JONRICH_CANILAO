using MiniForum.Infrastructure.Entities;

namespace MiniForum.Service.Interfaces
{
    public interface IPostService
    {
        IEnumerable<Post> GetAll();
        Post? GetById(int id);
        void Add(Post post);
        void Delete(int id);
    }
}

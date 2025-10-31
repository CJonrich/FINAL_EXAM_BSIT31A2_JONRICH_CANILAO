using MiniForum.Infrastructure.Entities;

namespace MiniForum.Service.Interfaces
{
	public interface ICommentService
	{
		IEnumerable<Comment> GetByPostId(int postId);
		void Add(Comment comment);
		void Delete(int id);
	}
}

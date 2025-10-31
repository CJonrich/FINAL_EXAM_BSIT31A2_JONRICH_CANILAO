namespace MiniForum.Infrastructure.Entities
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        // Foreign Key
        public int UserId { get; set; }
        public User? User { get; set; }

        // Navigation
        public ICollection<Comment>? Comments { get; set; }
    }
}

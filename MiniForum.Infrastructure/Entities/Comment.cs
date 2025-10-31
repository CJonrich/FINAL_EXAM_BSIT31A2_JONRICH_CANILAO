using MiniForum.Infrastructure.Entities;

public class Comment
{
    public int Id { get; set; }
    public string Text { get; set; }

    // Foreign key to Post
    public int PostId { get; set; }
    public Post Post { get; set; }

    // Foreign key to User
    public int UserId { get; set; }

    // 👇 Add navigation property for relationship
    public User User { get; set; }
}

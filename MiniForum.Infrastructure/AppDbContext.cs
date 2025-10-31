using Microsoft.EntityFrameworkCore;
using MiniForum.Infrastructure.Entities;

namespace MiniForum.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🧩 Post - Comment relationship
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Post)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🧩 User - Comment relationship
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments) // ✅ specify the navigation property in User
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict); // optional: use Restrict to prevent accidental deletes

            // 👇 Default moderator user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "moderator",
                    Password = "mod123",
                    Role = "Moderator"
                }
            );
        }

    }
}

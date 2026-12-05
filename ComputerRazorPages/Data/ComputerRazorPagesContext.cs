using Microsoft.EntityFrameworkCore;
using ComputerRazorPages.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ComputerRazorPages.Data
{
    public class ComputerRazorPagesContext : IdentityDbContext<IdentityUser>
    {
        public ComputerRazorPagesContext(DbContextOptions<ComputerRazorPagesContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movie { get; set; } = default!;
        public DbSet<Review> Review { get; set; } = default!;
        public DbSet<User> User { get; set; } = default!;
        public DbSet<WatchLog> WatchLog { get; set; } = default!;
        public DbSet<Favorite> Favorite { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chỉ giữ lại Index cho Title và ReleaseYear (Vì Price và ReleaseDate đã xóa)
            modelBuilder.Entity<Movie>()
                .HasIndex(m => new { m.Title, m.ReleaseYear })
                .IsUnique();

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Movie)
                .WithMany()
                .HasForeignKey(r => r.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<WatchLog>()
                .HasOne(w => w.Movie)
                .WithMany()
                .HasForeignKey(w => w.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Movie)
                .WithMany()
                .HasForeignKey(f => f.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
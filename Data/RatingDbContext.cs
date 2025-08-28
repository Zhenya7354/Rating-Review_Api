using Microsoft.EntityFrameworkCore;
using Rating.ReviewApi.Models;

namespace Rating.ReviewApi.Data
{
    public class RatingDbContext(DbContextOptions<RatingDbContext> options) : DbContext(options)
    {
        public DbSet<User> users => Set<User>();
        public DbSet<Item> items => Set<Item>();
        public DbSet<Review> reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>()
                .HasMany(i => i.Reviews)
                .WithOne(r => r.Item)
                .HasForeignKey(r => r.ItemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

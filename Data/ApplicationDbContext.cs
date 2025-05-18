using Microsoft.EntityFrameworkCore;
using foodswipe.Models;

namespace foodswipe.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<LikedRecipe> LikedRecipes { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Meal> Meals { get; set; } // Added DbSet for Meals

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure Meal to use idMeal as the primary key if not already configured by [Key] attribute
            // modelBuilder.Entity<Meal>().HasKey(m => m.idMeal);
        }
    }
}
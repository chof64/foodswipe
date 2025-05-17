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
    }
}
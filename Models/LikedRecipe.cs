using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Required for ForeignKey

namespace foodswipe.Models
{
    public class LikedRecipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string RecipeId { get; set; } // Added required keyword

        public DateTime LikedAt { get; set; }

        // Foreign Key for User
        [Required]
        public required string UserId { get; set; } // Added required keyword

        // Navigation property (optional, but good practice)
        // public User User { get; set; } // You would need to create a User model if you don't have one mapped to your DBContext
    }
}
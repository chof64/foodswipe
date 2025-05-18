using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace foodswipe.Models
{
    public class LikedRecipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string RecipeId { get; set; }

        public DateTime LikedAt { get; set; }

        [Required]
        public required string UserId { get; set; }
    }
}
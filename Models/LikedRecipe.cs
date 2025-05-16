using System;
using System.ComponentModel.DataAnnotations;

namespace foodswipe.Models
{
    public class LikedRecipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string RecipeId { get; set; }

        public DateTime LikedAt { get; set; }
    }
} 
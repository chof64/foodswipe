namespace foodswipe.Models
{
    public class LikedRecipeDisplayViewModel
    {
        public Meal MealDetails { get; set; }
        public int LikedRecipeEntryId { get; set; } // This will be the ID from the LikedRecipes table
    }
} 
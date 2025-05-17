namespace foodswipe.Models
{
    public class LikedRecipeDisplayViewModel
    {
        public required Meal MealDetails { get; set; } // Added required keyword
        public int LikedRecipeEntryId { get; set; } // This will be the ID from the LikedRecipes table
    }
}
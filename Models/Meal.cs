using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.WebUtilities;
using System.ComponentModel.DataAnnotations; // Added for [Key]

namespace foodswipe.Models
{
    public class Meal
    {
        [Key] // Designate idMeal as the primary key
        public string? idMeal { get; set; }
        public string? strMeal { get; set; }
        public string? strCategory { get; set; }
        public string? strArea { get; set; }
        public string? strInstructions { get; set; }
        public string? strMealThumb { get; set; }
        public string? strTags { get; set; }
        public string? strYoutube { get; set; }
        public string? strIngredient1 { get; set; }
        public string? strIngredient2 { get; set; }
        public string? strIngredient3 { get; set; }
        public string? strIngredient4 { get; set; }
        public string? strIngredient5 { get; set; }
        public string? strIngredient6 { get; set; }
        public string? strIngredient7 { get; set; }
        public string? strIngredient8 { get; set; }
        public string? strIngredient9 { get; set; }
        public string? strIngredient10 { get; set; }
        public string? strIngredient11 { get; set; }
        public string? strIngredient12 { get; set; }
        public string? strIngredient13 { get; set; }
        public string? strIngredient14 { get; set; }
        public string? strIngredient15 { get; set; }
        public string? strIngredient16 { get; set; }
        public string? strIngredient17 { get; set; }
        public string? strIngredient18 { get; set; }
        public string? strIngredient19 { get; set; }
        public string? strIngredient20 { get; set; }
        public string? strMeasure1 { get; set; }
        public string? strMeasure2 { get; set; }
        public string? strMeasure3 { get; set; }
        public string? strMeasure4 { get; set; }
        public string? strMeasure5 { get; set; }
        public string? strMeasure6 { get; set; }
        public string? strMeasure7 { get; set; }
        public string? strMeasure8 { get; set; }
        public string? strMeasure9 { get; set; }
        public string? strMeasure10 { get; set; }
        public string? strMeasure11 { get; set; }
        public string? strMeasure12 { get; set; }
        public string? strMeasure13 { get; set; }
        public string? strMeasure14 { get; set; }
        public string? strMeasure15 { get; set; }
        public string? strMeasure16 { get; set; }
        public string? strMeasure17 { get; set; }
        public string? strMeasure18 { get; set; }
        public string? strMeasure19 { get; set; }
        public string? strMeasure20 { get; set; }
        public string? strSource { get; set; }
        public string? strImageSource { get; set; }
        public string? strCreativeCommonsConfirmed { get; set; }
        public string? dateModified { get; set; }

        public string? SourceHostName
        {
            get
            {
                if (string.IsNullOrEmpty(strSource)) return null;
                try { return new Uri(strSource).Host; }
                catch { return strSource; } // Fallback if URI is invalid
            }
        }

        public string? YoutubeVideoId
        {
            get
            {
                if (string.IsNullOrEmpty(strYoutube)) return null;
                try
                {
                    Uri youtubeUri = new Uri(strYoutube);
                    var queryParams = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(youtubeUri.Query);
                    if (queryParams.TryGetValue("v", out var videoIdValue))
                    {
                        return videoIdValue.FirstOrDefault();
                    }
                    else if (youtubeUri.Host == "youtu.be")
                    {
                        return youtubeUri.AbsolutePath.TrimStart('/');
                    }
                    return null;
                }
                catch (UriFormatException) { return null; /* Invalid URI */ }
            }
        }

        public List<(string Ingredient, string Measure)> GetIngredients()
        {
            var ingredients = new List<(string, string)>();
            
            AddIngredientMeasure(ingredients, strIngredient1, strMeasure1);
            AddIngredientMeasure(ingredients, strIngredient2, strMeasure2);
            AddIngredientMeasure(ingredients, strIngredient3, strMeasure3);
            AddIngredientMeasure(ingredients, strIngredient4, strMeasure4);
            AddIngredientMeasure(ingredients, strIngredient5, strMeasure5);
            AddIngredientMeasure(ingredients, strIngredient6, strMeasure6);
            AddIngredientMeasure(ingredients, strIngredient7, strMeasure7);
            AddIngredientMeasure(ingredients, strIngredient8, strMeasure8);
            AddIngredientMeasure(ingredients, strIngredient9, strMeasure9);
            AddIngredientMeasure(ingredients, strIngredient10, strMeasure10);
            AddIngredientMeasure(ingredients, strIngredient11, strMeasure11);
            AddIngredientMeasure(ingredients, strIngredient12, strMeasure12);
            AddIngredientMeasure(ingredients, strIngredient13, strMeasure13);
            AddIngredientMeasure(ingredients, strIngredient14, strMeasure14);
            AddIngredientMeasure(ingredients, strIngredient15, strMeasure15);
            AddIngredientMeasure(ingredients, strIngredient16, strMeasure16);
            AddIngredientMeasure(ingredients, strIngredient17, strMeasure17);
            AddIngredientMeasure(ingredients, strIngredient18, strMeasure18);
            AddIngredientMeasure(ingredients, strIngredient19, strMeasure19);
            AddIngredientMeasure(ingredients, strIngredient20, strMeasure20);

            return ingredients;
        }

        private void AddIngredientMeasure(List<(string Ingredient, string Measure)> ingredients, string? ingredient, string? measure)
        {
            if (!string.IsNullOrWhiteSpace(ingredient))
            {
                ingredients.Add((ingredient, measure ?? ""));
            }
        }
    }

    public class MealApiResponse
    {
        public List<Meal>? Meals { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using foodswipe.Data;
using foodswipe.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization; // Add this line

namespace foodswipe.Controllers
{
    [Authorize] // Add this attribute
    public class LikedRecipesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<LikedRecipesController> _logger;

        public LikedRecipesController(ApplicationDbContext context, IHttpClientFactory httpClientFactory, ILogger<LikedRecipesController> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpGet("/likedrecipes")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Liked Recipes";
            var likedRecipeEntries = await _context.LikedRecipes.OrderByDescending(lr => lr.LikedAt).ToListAsync();
            var displayModels = new List<LikedRecipeDisplayViewModel>();
            var httpClient = _httpClientFactory.CreateClient();

            foreach (var entry in likedRecipeEntries)
            {
                try
                {
                    var response = await httpClient.GetAsync($"https://www.themealdb.com/api/json/v1/1/lookup.php?i={entry.RecipeId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        var mealApiResponse = JsonSerializer.Deserialize<MealApiResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        var meal = mealApiResponse?.Meals?.FirstOrDefault();
                        if (meal != null)
                        {
                            displayModels.Add(new LikedRecipeDisplayViewModel
                            {
                                MealDetails = meal,
                                LikedRecipeEntryId = entry.Id
                            });
                        }
                        else
                        {
                            _logger.LogWarning("Recipe with ID {RecipeId} not found in TheMealDB API or API response format issue.", entry.RecipeId);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Failed to fetch recipe ID {RecipeId} from TheMealDB API. Status Code: {StatusCode}", entry.RecipeId, response.StatusCode);
                    }
                }
                catch (HttpRequestException ex)
                {
                    _logger.LogError(ex, "Error fetching recipe ID {RecipeId} from TheMealDB API.", entry.RecipeId);
                    // Optionally, decide if you want to skip this recipe or show a placeholder
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Error deserializing recipe data for recipe ID {RecipeId} from TheMealDB API.", entry.RecipeId);
                }
            }
            return View(displayModels);
        }

        [HttpPost("/likedrecipes/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int likedRecipeEntryId)
        {
            if (likedRecipeEntryId <= 0)
            {
                return BadRequest("Invalid ID.");
            }

            var likedRecipe = await _context.LikedRecipes.FindAsync(likedRecipeEntryId);
            if (likedRecipe == null)
            {
                _logger.LogWarning("Attempted to delete a liked recipe with ID {LikedRecipeEntryId} that was not found.", likedRecipeEntryId);
                TempData["ErrorMessage"] = "Could not find the recipe to remove.";
                return RedirectToAction(nameof(Index));
            }

            _context.LikedRecipes.Remove(likedRecipe);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Recipe removed from your liked list.";
            return RedirectToAction(nameof(Index));
        }
    }
}
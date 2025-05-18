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
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace foodswipe.Controllers
{
    [Authorize]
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

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var likedRecipeEntries = await _context.LikedRecipes
                                             .Where(lr => lr.UserId == userId)
                                             .OrderByDescending(lr => lr.LikedAt)
                                             .ToListAsync();

            var displayModels = new List<LikedRecipeDisplayViewModel>();
            var httpClient = _httpClientFactory.CreateClient();

            foreach (var entry in likedRecipeEntries)
            {
                var meal = await _context.Meals.FindAsync(entry.RecipeId);

                if (meal == null)
                {
                    _logger.LogInformation("Meal with ID {RecipeId} not found in local DB, fetching from API.", entry.RecipeId);
                    try
                    {
                        var response = await httpClient.GetAsync($"https://www.themealdb.com/api/json/v1/1/lookup.php?i={entry.RecipeId}");
                        if (response.IsSuccessStatusCode)
                        {
                            var jsonString = await response.Content.ReadAsStringAsync();
                            var mealApiResponse = JsonSerializer.Deserialize<MealApiResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            meal = mealApiResponse?.Meals?.FirstOrDefault();
                            if (meal != null && !string.IsNullOrEmpty(meal.idMeal))
                            {
                                var existingMeal = await _context.Meals.FindAsync(meal.idMeal);
                                if (existingMeal == null)
                                {
                                    _context.Meals.Add(meal);
                                    await _context.SaveChangesAsync();
                                    _logger.LogInformation("Saved new meal with ID {RecipeId} from API to DB.", meal.idMeal);
                                }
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
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Error deserializing recipe data for recipe ID {RecipeId} from TheMealDB API.", entry.RecipeId);
                    }
                }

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
                    _logger.LogWarning("Could not retrieve meal with ID {RecipeId} from DB or API.", entry.RecipeId);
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

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var likedRecipe = await _context.LikedRecipes
                                      .FirstOrDefaultAsync(lr => lr.Id == likedRecipeEntryId && lr.UserId == userId);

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
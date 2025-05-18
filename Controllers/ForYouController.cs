using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging; // Added for ILogger
using foodswipe.Data; // Added for ApplicationDbContext
using System; // Added for DateTime
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims; // Added for User.FindFirstValue
using Microsoft.EntityFrameworkCore; // Add this for FirstOrDefaultAsync

namespace foodswipe.Controllers
{
    [Authorize] // Add this attribute
    public class ForYouController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ForYouController> _logger;
        private readonly ApplicationDbContext _context; // Added DbContext

        public ForYouController(IHttpClientFactory httpClientFactory, ILogger<ForYouController> logger, ApplicationDbContext context) // Injected DbContext
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _context = context; // Assigned DbContext
        }

        [HttpGet("/foryou")] // This route now handled by this controller
        public async Task<IActionResult> ForYou() // Renamed from Index to ForYou
        {
            ViewData["Title"] = "For You";
            var httpClient = _httpClientFactory.CreateClient();
            Meal? meal = null; // Initialize meal as nullable

            try
            {
                // Try to fetch from API first
                var response = await httpClient.GetAsync("https://www.themealdb.com/api/json/v1/1/random.php");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var mealApiResponse = JsonSerializer.Deserialize<MealApiResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    meal = mealApiResponse?.Meals?.FirstOrDefault();
                    if (meal != null && !string.IsNullOrEmpty(meal.idMeal))
                    {
                        // Save to database if not already present
                        var existingMeal = await _context.Meals.FindAsync(meal.idMeal);
                        if (existingMeal == null)
                        {
                            _context.Meals.Add(meal);
                            await _context.SaveChangesAsync();
                        }
                        return View(meal);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to fetch a successful response from TheMealDB API. Status Code: {StatusCode}", response.StatusCode);
                    // Fallback to database if API fails
                    meal = await GetRandomMealFromDb();
                    if (meal != null)
                    {
                        _logger.LogInformation("Serving random meal from database as API fallback.");
                        return View(meal);
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching recipe from TheMealDB API. Attempting to use database fallback.");
                // Fallback to database if API request fails
                meal = await GetRandomMealFromDb();
                if (meal != null)
                {
                    _logger.LogInformation("Serving random meal from database due to HttpRequestException.");
                    return View(meal);
                }
                ViewData["ErrorMessage"] = "Failed to connect to the recipe service. Please check your network connection. No local recipes available.";
                return View(new Meal()); // Pass an empty meal or a specific error view model
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing recipe data from TheMealDB API.");
                // Potentially try DB fallback here too if appropriate, though this is an API data issue
                meal = await GetRandomMealFromDb();
                if (meal != null)
                {
                     _logger.LogInformation("Serving random meal from database due to JsonException.");
                    return View(meal);
                }
                ViewData["ErrorMessage"] = "There was an issue processing the recipe data. No local recipes available.";
                return View(new Meal()); // Pass an empty meal or a specific error view model
            }

            // If API failed and DB fallback also yielded no meal (or wasn't applicable for the error)
            if (meal == null)
            {
                 _logger.LogWarning("Failed to fetch from API and no meal found in DB fallback.");
                 // Try to get any meal from DB if the API failed initially and the first DB attempt (if any) didn't work
                 meal = await GetRandomMealFromDb();
                 if (meal != null)
                 {
                     _logger.LogInformation("Serving random meal from database as a last resort.");
                     return View(meal);
                 }
                 ViewData["ErrorMessage"] = "Could not retrieve a recipe at this time. Please try again later. No local recipes available.";
            }
            // Ensure a Meal object is always passed to the view, even if it's empty or represents an error state.
            return View(meal ?? new Meal());
        }

        private async Task<Meal?> GetRandomMealFromDb()
        {
            var rowCount = await _context.Meals.CountAsync();
            if (rowCount == 0)
            {
                return null;
            }
            var randomIndex = new Random().Next(0, rowCount);
            return await _context.Meals.Skip(randomIndex).FirstOrDefaultAsync();
        }

        [HttpPost("/foryou/like")]
        [ValidateAntiForgeryToken] // Good practice for POST actions
        public async Task<IActionResult> LikeRecipe(string recipeId)
        {
            if (string.IsNullOrEmpty(recipeId))
            {
                return RedirectToAction(nameof(ForYou));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Get current user's ID
            if (string.IsNullOrEmpty(userId))
            {
                // This case should ideally not be hit if [Authorize] is working correctly
                // but as a safeguard:
                return Unauthorized(); // Or RedirectToAction("Login", "Account");
            }

            // Check if the user has already liked this recipe
            var existingLike = await _context.LikedRecipes
                                        .FirstOrDefaultAsync(lr => lr.RecipeId == recipeId && lr.UserId == userId);

            if (existingLike != null)
            {
                // User has already liked this recipe, perhaps provide feedback or just redirect
                // TempData["InfoMessage"] = "You have already liked this recipe.";
                return RedirectToAction(nameof(ForYou));
            }

            var likedRecipe = new LikedRecipe
            {
                RecipeId = recipeId,
                LikedAt = DateTime.UtcNow,
                UserId = userId // Save the UserId
            };

            _context.LikedRecipes.Add(likedRecipe);
            await _context.SaveChangesAsync();

            // Optionally: add a success message to TempData
            // TempData["SuccessMessage"] = "Recipe liked!";
            return RedirectToAction(nameof(ForYou));
        }
    }
}
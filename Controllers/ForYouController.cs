using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging; // Added for ILogger
using foodswipe.Data; // Added for ApplicationDbContext
using System; // Added for DateTime
using Microsoft.AspNetCore.Authorization; // Add this line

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
            try
            {
                var response = await httpClient.GetAsync("https://www.themealdb.com/api/json/v1/1/random.php");

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var mealApiResponse = JsonSerializer.Deserialize<MealApiResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    var meal = mealApiResponse?.Meals?.FirstOrDefault();
                    if (meal != null)
                    {
                        // The view will now be Views/ForYou/ForYou.cshtml by convention
                        return View(meal);
                    }
                }
                _logger.LogWarning("Failed to fetch a successful response from TheMealDB API. Status Code: {StatusCode}", response.StatusCode);
                ViewData["ErrorMessage"] = "Could not retrieve a recipe at this time. Please try again later.";
                return View(new Meal());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error fetching recipe from TheMealDB API.");
                ViewData["ErrorMessage"] = "Failed to connect to the recipe service. Please check your network connection.";
                return View(new Meal());
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing recipe data from TheMealDB API.");
                ViewData["ErrorMessage"] = "There was an issue processing the recipe data.";
                return View(new Meal());
            }
        }

        [HttpPost("/foryou/like")]
        [ValidateAntiForgeryToken] // Good practice for POST actions
        public async Task<IActionResult> LikeRecipe(string recipeId)
        {
            if (string.IsNullOrEmpty(recipeId))
            {
                // Optionally: add a tempdata message for the user
                return RedirectToAction(nameof(ForYou));
            }

            var likedRecipe = new LikedRecipe
            {
                RecipeId = recipeId,
                LikedAt = DateTime.UtcNow
            };

            _context.LikedRecipes.Add(likedRecipe);
            await _context.SaveChangesAsync();

            // Optionally: add a success message to TempData
            // TempData["SuccessMessage"] = "Recipe liked!";
            return RedirectToAction(nameof(ForYou));
        }
    }
}
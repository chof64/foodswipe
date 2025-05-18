using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using foodswipe.Data;
using Microsoft.EntityFrameworkCore;

namespace foodswipe.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<RecipeController> _logger;
        private readonly ApplicationDbContext _context;

        public RecipeController(IHttpClientFactory httpClientFactory, ILogger<RecipeController> logger, ApplicationDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _context = context;
        }

        [HttpGet("/recipe")]
        public async Task<IActionResult> Recipe(string id, string? from = null)
        {
            ViewData["Title"] = "Recipe";
            ViewData["AttemptedRecipeId"] = id;
            if (!string.IsNullOrEmpty(from))
            {
                ViewData["CameFrom"] = from;
            }

            if (string.IsNullOrEmpty(id))
            {
                _logger.LogInformation("Recipe ID not provided. Redirecting to /foryou.");
                return RedirectToAction("ForYou", "ForYou");
            }

            Meal? meal = null;

            meal = await _context.Meals.FindAsync(id);

            if (meal != null)
            {
                _logger.LogInformation("Serving recipe with ID {RecipeId} from local DB.", id);
                ViewData["Title"] = meal.strMeal ?? "Recipe";
                return View("Recipe", meal);
            }

            _logger.LogInformation("Recipe with ID {RecipeId} not found in local DB, fetching from API.", id);
            var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var apiUrl = $"https://www.themealdb.com/api/json/v1/1/lookup.php?i={id}";
                var response = await httpClient.GetAsync(apiUrl);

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
                        ViewData["Title"] = meal.strMeal ?? "Recipe";
                        return View("Recipe", meal);
                    }
                    else
                    {
                        _logger.LogWarning("No meal found for ID: {RecipeId} from API after DB miss.", id);
                        ViewData["ErrorMessage"] = $"Sorry, we couldn't find a recipe with ID '{id}'. It might be invalid or unavailable.";
                        return View("Recipe", new Meal());
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to fetch a successful response from TheMealDB API for recipe ID {RecipeId}. Status: {StatusCode}", id, response.StatusCode);
                    ViewData["ErrorMessage"] = "Could not retrieve the recipe at this time. The external service may be down. Please try again later.";
                    return View("Recipe", new Meal());
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error fetching recipe with ID: {RecipeId}", id);
                ViewData["ErrorMessage"] = "Failed to connect to the recipe service. Please check your network connection.";
                return View("Recipe", new Meal());
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization error for recipe with ID: {RecipeId}", id);
                ViewData["ErrorMessage"] = "There was an issue processing the recipe data.";
                return View("Recipe", new Meal());
            }
        }
    }
}

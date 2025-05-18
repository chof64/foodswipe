using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using foodswipe.Data;
using System;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace foodswipe.Controllers
{
    [Authorize]
    public class ForYouController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ForYouController> _logger;
        private readonly ApplicationDbContext _context;

        public ForYouController(IHttpClientFactory httpClientFactory, ILogger<ForYouController> logger, ApplicationDbContext context)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _context = context;
        }

        [HttpGet("/foryou")]
        public async Task<IActionResult> ForYou()
        {
            ViewData["Title"] = "For You";
            var httpClient = _httpClientFactory.CreateClient();
            Meal? meal = null;

            try
            {
                var response = await httpClient.GetAsync("https://www.themealdb.com/api/json/v1/1/random.php");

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
                        }
                        return View(meal);
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to fetch a successful response from TheMealDB API. Status Code: {StatusCode}", response.StatusCode);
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
                meal = await GetRandomMealFromDb();
                if (meal != null)
                {
                    _logger.LogInformation("Serving random meal from database due to HttpRequestException.");
                    return View(meal);
                }
                ViewData["ErrorMessage"] = "Failed to connect to the recipe service. Please check your network connection. No local recipes available.";
                return View(new Meal());
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Error deserializing recipe data from TheMealDB API.");
                meal = await GetRandomMealFromDb();
                if (meal != null)
                {
                     _logger.LogInformation("Serving random meal from database due to JsonException.");
                    return View(meal);
                }
                ViewData["ErrorMessage"] = "There was an issue processing the recipe data. No local recipes available.";
                return View(new Meal());
            }

            if (meal == null)
            {
                 _logger.LogWarning("Failed to fetch from API and no meal found in DB fallback.");
                 meal = await GetRandomMealFromDb();
                 if (meal != null)
                 {
                     _logger.LogInformation("Serving random meal from database as a last resort.");
                     return View(meal);
                 }
                 ViewData["ErrorMessage"] = "Could not retrieve a recipe at this time. Please try again later. No local recipes available.";
            }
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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LikeRecipe(string recipeId)
        {
            if (string.IsNullOrEmpty(recipeId))
            {
                return RedirectToAction(nameof(ForYou));
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var existingLike = await _context.LikedRecipes
                                        .FirstOrDefaultAsync(lr => lr.RecipeId == recipeId && lr.UserId == userId);

            if (existingLike != null)
            {
                return RedirectToAction(nameof(ForYou));
            }

            var likedRecipe = new LikedRecipe
            {
                RecipeId = recipeId,
                LikedAt = DateTime.UtcNow,
                UserId = userId
            };

            _context.LikedRecipes.Add(likedRecipe);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ForYou));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging; // Added for ILogger

namespace foodswipe.Controllers
{
    public class ForYouController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ForYouController> _logger;

        public ForYouController(IHttpClientFactory httpClientFactory, ILogger<ForYouController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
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
    }
} 
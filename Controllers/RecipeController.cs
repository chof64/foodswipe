using Microsoft.AspNetCore.Mvc;
using foodswipe.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;

namespace foodswipe.Controllers
{
    public class RecipeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RecipeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("/foryou")] // Added route attribute for /foryou
        public async Task<IActionResult> ForYou() // Renamed method from RandomRecipe
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync("https://www.themealdb.com/api/json/v1/1/random.php");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var mealApiResponse = JsonSerializer.Deserialize<MealApiResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var meal = mealApiResponse?.Meals?.FirstOrDefault();
                if (meal != null)
                {
                    return View("ForYou", meal); // Ensure view name matches the renamed .cshtml file
                }
            }
            // Handle error or no meal found
            ViewData["ErrorMessage"] = "Could not retrieve a recipe at this time. Please try again later.";
            return View("ForYou", new Meal()); // Ensure view name matches
        }
    }
}

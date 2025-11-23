using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShopKartCapstoneMVC.Models;

namespace ShopKartCapstoneMVC.Controllers
{
    public class LocationsController : Controller
    {
        public IHttpClientFactory HttpClientFactoryForTesting { get; set; }

        // Your action methods go here...

        public LocationsController()
        {
            // Default constructor
        }
        public async Task<IActionResult> Index()
        {
            List<Location> Locations = new List<Location>();

            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync("http://localhost:5260/api/Locations"))
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();

                    Locations = JsonConvert.DeserializeObject<List<Location>>(apiResponse);

                }

                return View(Locations);

            }

        }
    }
}

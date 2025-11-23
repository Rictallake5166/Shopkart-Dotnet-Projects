using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using ShopKartCapstoneMVC.Models;

using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;


namespace ShopKartCapstoneMVC.Controllers
{
    public class ProductCategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductCategoriesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryIdAsync(int categoryId)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"http://localhost:5260/api/ProductCategories/{categoryId}"))
                {
                    response.EnsureSuccessStatusCode();
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<IEnumerable<Product>>(content);
                }
            }
        }

        
        [ResponseCache(Duration = 30)]
        public async Task<ActionResult> DailyNeeds(string sortOrder)
        {

            var products = await GetProductsByCategoryIdAsync(1);
            switch (sortOrder)
            {
                case "PriceAsc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    break;
            }
            return View(products);
        }

        [ResponseCache(Duration = 30)]
        public async Task<ActionResult> Grocery(string sortOrder)
        {
            var products = await GetProductsByCategoryIdAsync(2);
            switch (sortOrder)
            {
                case "PriceAsc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    break;
            }
            return View(products);
        }

        [ResponseCache(Duration = 30)]
        public async Task<ActionResult> Fashion(string sortOrder)
        {
            var products = await GetProductsByCategoryIdAsync(3);
            switch (sortOrder)
            {
                case "PriceAsc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    break;
            }
            return View(products);
        }

        [ResponseCache(Duration = 30)]
        public async Task<ActionResult> Sports(string sortOrder)
        {
            var products = await GetProductsByCategoryIdAsync(4);
            switch (sortOrder)
            {
                case "PriceAsc":
                    products = products.OrderBy(p => p.Price).ToList();
                    break;
                case "PriceDesc":
                    products = products.OrderByDescending(p => p.Price).ToList();
                    break;
                default:
                    break;
            }
            return View(products);
        }


        public async Task<IEnumerable<Product>> GetProductsBySearchAsync(string searchTerm)

        {

            using (var httpClient = new HttpClient())

            {

                using (var response = await httpClient.GetAsync($"http://localhost:5260/api/ProductCategories/search/{searchTerm}"))

                {

                    response.EnsureSuccessStatusCode();

                    var content = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<IEnumerable<Product>>(content);

                }

            }

        }

        public async Task<ActionResult> Search(string sortOrder, string searchTerm)
        {
            var products = await GetProductsBySearchAsync(searchTerm);
            TempData["SearchTerm"] = searchTerm;
            return View(products);
        }
    }
}


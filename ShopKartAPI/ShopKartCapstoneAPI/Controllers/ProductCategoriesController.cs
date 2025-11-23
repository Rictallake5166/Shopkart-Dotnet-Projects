using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopKartCapstoneAPI.Models;
using ShopKartCapstoneAPI.Repositories.Interfaces;

namespace ShopKartCapstoneAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCategoriesController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductCategoriesController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }


        [HttpGet("{categoryid}")]
        public ActionResult<IEnumerable<Product>> GetProductsbyCategoryId([FromRoute] int categoryid)
        {
            var products = _productRepository.GetProductsByCategoryId(categoryid);
            return Ok(products);
        }

        [HttpGet("search/{searchTerm}")]
        public ActionResult<IEnumerable<Product>> GetProductsBySearch([FromRoute] string searchTerm)
        {
            var products = _productRepository.GetProductsBySearch(searchTerm);
            if (products == null || !products.Any())
            {
                return NotFound();
            }
            return Ok(products);
        }
      
    }
}

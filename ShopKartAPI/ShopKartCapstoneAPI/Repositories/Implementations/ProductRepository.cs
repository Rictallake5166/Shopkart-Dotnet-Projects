using ShopKartCapstoneAPI.Repositories.Interfaces;
using ShopKartCapstoneAPI.DBCONTEXT;
using ShopKartCapstoneAPI.Models;

namespace ShopKartCapstoneAPI.Repositories.Implementations
{
    public class ProductRepository:IProductRepository
    {
        private readonly Appdbcontext _appdbcontext;

        public ProductRepository(Appdbcontext appdbcontext)
        {
            _appdbcontext = appdbcontext;
        }
        public IEnumerable<Product> GetProductsByCategoryId(int categoryId)
        {
            return _appdbcontext.Products.Where(p => p.ProductCategoryId == categoryId).ToList();
        }

        public IEnumerable<Product> GetProductsBySearch(string searchTerm)
        {
            return _appdbcontext.Products.Where(p => p.Name.Contains(searchTerm)).ToList();
        }
    }
}

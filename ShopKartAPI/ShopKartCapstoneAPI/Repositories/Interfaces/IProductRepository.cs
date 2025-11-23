using ShopKartCapstoneAPI.Models;

namespace ShopKartCapstoneAPI.Repositories.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetProductsByCategoryId(int categoryId);
        IEnumerable<Product> GetProductsBySearch(string seachTerm);
    }
}

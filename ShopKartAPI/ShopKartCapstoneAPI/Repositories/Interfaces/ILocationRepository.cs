using Microsoft.AspNetCore.Mvc;
using ShopKartCapstoneAPI.Models;

namespace ShopKartCapstoneAPI.Repositories.Interfaces
{
    public interface ILocationRepository
    {
        public IEnumerable<Location> getalllocations();
    }
}

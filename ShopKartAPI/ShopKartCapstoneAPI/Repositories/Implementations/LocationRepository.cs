using ShopKartCapstoneAPI.DBCONTEXT;
using ShopKartCapstoneAPI.Repositories.Interfaces;
using ShopKartCapstoneAPI.Models;
using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace ShopKartCapstoneAPI.Repositories.Implementations
{
    public class LocationRepository:ILocationRepository
    {
        private readonly Appdbcontext _appdbcontext;
        public LocationRepository(Appdbcontext appdbcontext)
        {
            _appdbcontext = appdbcontext;
        }

        public IEnumerable<Location> getalllocations()
        {
            List<Location> Locations = _appdbcontext.Locations.ToList();
            return Locations;
        }
    }
}

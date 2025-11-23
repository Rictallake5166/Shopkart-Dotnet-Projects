using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace ShopKartCapstoneAPI.Models
{
    public class Location
    {
        [DisplayName("Location")]
        [Key]
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }
    
}

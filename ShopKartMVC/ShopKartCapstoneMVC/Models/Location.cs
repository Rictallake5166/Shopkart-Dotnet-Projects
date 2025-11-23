using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace ShopKartCapstoneMVC.Models
{
    public class Location
    {
        [Key] 
        [DisplayName("Location")]
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }
}

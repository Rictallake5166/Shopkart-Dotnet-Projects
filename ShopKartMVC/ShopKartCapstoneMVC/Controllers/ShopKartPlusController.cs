using Microsoft.AspNetCore.Mvc;

 
namespace ShopKart.Controllers

{

    public class ShopKartPlusController : Controller

    {

        public IActionResult Index()

        {

            try

            {

                return View();

            }

            catch (Exception ex)

            {

                return RedirectToAction("Error", "Home");

            }

        }

    }

}

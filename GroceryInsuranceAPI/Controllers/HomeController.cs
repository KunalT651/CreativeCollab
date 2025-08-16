using Microsoft.AspNetCore.Mvc;

namespace GroceryInsuranceAPI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 
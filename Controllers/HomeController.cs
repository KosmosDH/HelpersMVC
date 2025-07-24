using Microsoft.AspNetCore.Mvc;

namespace HelpersMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace CheckPoint002.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

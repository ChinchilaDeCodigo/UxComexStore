using Microsoft.AspNetCore.Mvc;

namespace UxComexStore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace CrudWeb.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

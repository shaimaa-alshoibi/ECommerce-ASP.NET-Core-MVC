using Microsoft.AspNetCore.Mvc;

namespace MVC_Project.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

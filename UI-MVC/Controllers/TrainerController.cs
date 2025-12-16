using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers
{
    public class TrainerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
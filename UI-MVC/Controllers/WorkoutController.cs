using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class WorkoutController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}
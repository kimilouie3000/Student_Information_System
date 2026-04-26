using Microsoft.AspNetCore.Mvc;

namespace StudentInformationSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}

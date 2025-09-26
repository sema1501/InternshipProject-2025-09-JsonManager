using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using JsonManager.Web.Models;

namespace JsonManager.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Varsayılan Index sayfası -> JsonController.Index'e yönlendirsin
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Json");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

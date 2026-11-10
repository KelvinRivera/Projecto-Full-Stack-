using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CEMS.Models;

namespace CEMS.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // NFR-SEC-005: reached by UseExceptionHandler in non-Development for GET and POST failures.
    // No verb attribute so re-executed POST requests also reach it; no fault details are rendered.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

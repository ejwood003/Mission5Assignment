using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission5Assignment.Models;

namespace Mission5Assignment.Controllers;

/// <summary>
/// Handles requests for the main pages: the Cosmere hobby page and the tutoring calculator.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Serves the main hobby page (Cosmere fan page with reading flowchart and tierlist).
    /// </summary>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Serves the tutor calculator page where users can compute tutoring cost from hours and hourly rate.
    /// </summary>
    public IActionResult Calculator()
    {
        return View();
    }

    /// <summary>
    /// Serves the error page when an unhandled exception occurs. Response is not cached so each error shows current request info.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

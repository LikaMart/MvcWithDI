using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcWithDI.Models;
using MvcWithDI.Services;

namespace MvcWithDI.Controllers;

public class HomeController : Controller
{
    private readonly IGreetingService _greetingService;
    private readonly IBookService _bookService;

    // Constructor Injection
    public HomeController(IGreetingService greetingService, IBookService bookService)
    {
        _greetingService = greetingService;
        _bookService = bookService;
    }

    public IActionResult Index()
    {
        ViewData["Greeting"] = _greetingService.GetGreeting();
        ViewData["BookCount"] = _bookService.Search(null).Count;
        return View();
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

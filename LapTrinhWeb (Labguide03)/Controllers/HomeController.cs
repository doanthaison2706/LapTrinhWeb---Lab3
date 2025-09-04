using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LapTrinhWeb__Labguide03_.Models;

namespace LapTrinhWeb__Labguide03_.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // giả lập danh sách sản phẩm mới nhất
        var products = new List<string>
            {
                "Nồi cơm điện cao tần Nagakawa NAG0102",
                "Nồi cơm điện cao tần Nagakawa NAG0103",
                "Nồi cơm điện cao tần Nagakawa NAG0104"
            };

        return View(products);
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


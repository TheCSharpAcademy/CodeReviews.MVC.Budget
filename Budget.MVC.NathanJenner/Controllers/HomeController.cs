using System.Diagnostics;
using Budget.MVC.NathanJenner.Models;
using Microsoft.AspNetCore.Mvc;

namespace Budget.MVC.NathanJenner.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}

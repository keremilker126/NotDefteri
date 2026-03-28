using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NotDefteri.Models;

namespace NotDefteri.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}

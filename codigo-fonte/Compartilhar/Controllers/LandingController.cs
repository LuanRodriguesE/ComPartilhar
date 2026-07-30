using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
namespace Compartilhar.Controllers;

public class LandingController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}

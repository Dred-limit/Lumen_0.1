using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace Lumen.Controllers;

public class CollectionsController : Controller
{
    // 
    // GET: /Collections/
    public IActionResult Index()
    {
        return View();
    }
    // 
    // GET: /Collections/Wrlcome 
    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = "Hello " + name;
        ViewData["NumTimes"] = numTimes;
        return View();
    }
}

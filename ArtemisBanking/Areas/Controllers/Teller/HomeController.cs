using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{ 
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
        
    public class HomeController : Controller
    {
       
        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard Cajero";
            return View("~/Views/Areas/Teller/Home/Index.cshtml");
        }
    }
}

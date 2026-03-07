using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "Teller")]
        [Area("Teller")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard Cajero";
            return View("~/Views/Areas/Teller/Home/Index.cshtml");
        }
    }
}

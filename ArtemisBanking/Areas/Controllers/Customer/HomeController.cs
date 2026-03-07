using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "Customer")]
        [Area("Customer")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Mis Productos";
            return View("~/Views/Areas/Customer/Home/Index.cshtml");
        }
    }
}

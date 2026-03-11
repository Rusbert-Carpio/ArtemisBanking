using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class HomeController : Controller
    {
        
        
        public IActionResult Index()
        {
            ViewData["Title"] = "Mis Productos";
            return View("~/Views/Areas/Customer/Home/Index.cshtml");
        }
    }
}

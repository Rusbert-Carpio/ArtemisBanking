using ArtemisBanking.Core.Aplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public HomeController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        private const string IndexView = "~/Views/Areas/Admin/Home/Index.cshtml";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var dashboard = await _dashboardService.GetDashboardAsync();
                return View(IndexView, dashboard);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(IndexView, new Core.Aplication.Dtos.Dashboard.DashboardDto());
            }
        }
    }
}
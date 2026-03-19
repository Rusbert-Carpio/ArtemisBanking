using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class HomeController : Controller
    {
        private readonly ITellerDashboardService _dashBoardService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        private const string IndexView = "~/Views/Areas/Teller/Home/Index.cshtml";

        public HomeController(ITellerDashboardService dashBoardService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            _dashBoardService = dashBoardService;
            _userManager = userManager;
            _mapper = mapper;
        }

        private async Task<ApplicationUser?> GetUserSession()
            => await _userManager.GetUserAsync(User);

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var teller = await GetUserSession();
                var dashboard = await _dashBoardService.GetDashboardAsync(teller?.Id ?? "");

                var dashboardVm = _mapper.Map<TellerDashboardViewModel>(dashboard);

                return View(IndexView, dashboardVm);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessages"] = ex.Message;
                return View(IndexView);
            }
        }
    }
}
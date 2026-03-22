using ArtemisBanking.Core.Aplication.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class HomeController : Controller
    {
        private readonly ICustomerDashboardService _customerDashboardService;

        public HomeController(ICustomerDashboardService customerDashboardService)
        {
            _customerDashboardService = customerDashboardService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Mis Productos";

            var vm = await _customerDashboardService.GetDashboardAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View("~/Views/Areas/Customer/Home/Index.cshtml", vm);
        }

        public async Task<IActionResult> AccountDetails(int id)
        {
            ViewData["Title"] = "Detalle de Cuenta";

            var vm = await _customerDashboardService.GetAccountDetailAsync(id);

            if (vm == null)
                return RedirectToAction(nameof(Index));

            return View("~/Views/Areas/Customer/Home/AccountDetails.cshtml", vm);
        }

        public async Task<IActionResult> LoanDetails(int id)
        {
            ViewData["Title"] = "Detalle de Préstamo";

            var vm = await _customerDashboardService.GetLoanDetailAsync(id);

            if (vm == null)
                return RedirectToAction(nameof(Index));

            return View("~/Views/Areas/Customer/Home/LoanDetails.cshtml", vm);
        }

        public async Task<IActionResult> CreditCardDetails(int id)
        {
            ViewData["Title"] = "Detalle de Tarjeta";

            var vm = await _customerDashboardService.GetCreditCardDetailAsync(id);

            if (vm == null)
                return RedirectToAction(nameof(Index));

            return View("~/Views/Areas/Customer/Home/CreditCardDetails.cshtml", vm);
        }
    }
}

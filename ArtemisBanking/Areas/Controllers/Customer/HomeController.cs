using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class HomeController : Controller
    {
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IApplicationUserService _applicationUserService;

        public HomeController(
            ICustomerDashboardService customerDashboardService,
            IApplicationUserService applicationUserService)
        {
            _customerDashboardService = customerDashboardService;
            _applicationUserService = applicationUserService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Mis Productos";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = await _customerDashboardService.GetDashboardAsync(loggedUser.Id);

            return View("~/Views/Areas/Customer/Home/Index.cshtml", vm);
        }

        public async Task<IActionResult> AccountDetails(int id)
        {
            ViewData["Title"] = "Detalle de Cuenta";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var dashboard = await _customerDashboardService.GetDashboardAsync(loggedUser.Id);
            var account = dashboard.SavingAccounts.FirstOrDefault(x => x.Id == id);

            if (account == null)
                return RedirectToAction(nameof(Index));

            var transactions = await _customerDashboardService.GetAccountTransactionsAsync(id, loggedUser.Id);

            var vm = new CustomerAccountDetailViewModel
            {
                Account = account,
                Transactions = transactions
            };

            return View("~/Views/Areas/Customer/Home/AccountDetails.cshtml", vm);
        }

        public async Task<IActionResult> LoanDetails(int id)
        {
            ViewData["Title"] = "Detalle de Préstamo";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var dashboard = await _customerDashboardService.GetDashboardAsync(loggedUser.Id);
            var loan = dashboard.Loans.FirstOrDefault(x => x.Id == id);

            if (loan == null)
                return RedirectToAction(nameof(Index));

            var installments = await _customerDashboardService.GetLoanInstallmentsAsync(id, loggedUser.Id);

            var vm = new CustomerLoanDetailViewModel
            {
                Loan = loan,
                Installments = installments
            };

            return View("~/Views/Areas/Customer/Home/LoanDetails.cshtml", vm);
        }

        public async Task<IActionResult> CreditCardDetails(int id)
        {
            ViewData["Title"] = "Detalle de Tarjeta";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var dashboard = await _customerDashboardService.GetDashboardAsync(loggedUser.Id);
            var creditCard = dashboard.CreditCards.FirstOrDefault(x => x.Id == id);

            if (creditCard == null)
                return RedirectToAction(nameof(Index));

            var transactions = await _customerDashboardService.GetCreditCardTransactionsAsync(id, loggedUser.Id);

            var vm = new CustomerCreditCardDetailViewModel
            {
                CreditCard = creditCard,
                Transactions = transactions
            };

            return View("~/Views/Areas/Customer/Home/CreditCardDetails.cshtml", vm);
        }
    }
}
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class LoanPaymentController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IAccountTransactionService _accountTransactionService;

        private const string CreateView = "~/Views/Areas/Customer/LoanPayment/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/LoanPayment/Confirm.cshtml";

        public LoanPaymentController(
            IApplicationUserService applicationUserService,
            ICustomerDashboardService customerDashboardService,
            IAccountTransactionService accountTransactionService)
        {
            _applicationUserService = applicationUserService;
            _customerDashboardService = customerDashboardService;
            _accountTransactionService = accountTransactionService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Pago de Préstamo";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = new CustomerLoanPaymentViewModel();
            await LoadDropdowns(vm, loggedUser.Id);

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerLoanPaymentViewModel vm)
        {
            ViewData["Title"] = "Pago de Préstamo";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var dto = new PayInstallmentDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                loanNumber = vm.LoanNumber,
                amount = vm.Amount,
                TellerId = loggedUser.Id
            };

            var validation = await _accountTransactionService.ValidateLoanPayment(dto);

            if (!validation.Success)
            {
                foreach (var message in validation.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            TempData["OriginAccountNumber"] = vm.OriginAccountNumber;
            TempData["LoanNumber"] = vm.LoanNumber;
            TempData["Amount"] = vm.Amount.ToString();

            return View(ConfirmView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var originAccountNumber = TempData["OriginAccountNumber"]?.ToString();
            var loanNumber = TempData["LoanNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(loanNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un pago pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var dto = new PayInstallmentDto
            {
                OriginAccountNumber = originAccountNumber,
                loanNumber = loanNumber,
                amount = amount,
                TellerId = loggedUser.Id
            };

            var result = await _accountTransactionService.PayLoanAsync(dto);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el pago.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Pago de préstamo realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }

        private async Task LoadDropdowns(CustomerLoanPaymentViewModel vm, string customerId)
        {
            var dashboard = await _customerDashboardService.GetDashboardAsync(customerId);

            vm.OriginAccounts = dashboard.SavingAccounts
                .Where(a => a.IsActive)
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();

            vm.Loans = dashboard.Loans
                .Select(l => new SelectListItem
                {
                    Value = l.LoanNumber,
                    Text = $"{l.LoanNumber} - Pendiente: {l.PendingAmount:C}"
                })
                .ToList();
        }
    }
}
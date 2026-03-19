using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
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
    public class CashAdvanceController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IAccountTransactionService _accountTransactionService;

        private const string CreateView = "~/Views/Areas/Customer/CashAdvance/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/CashAdvance/Confirm.cshtml";

        public CashAdvanceController(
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
            ViewData["Title"] = "Avance de Efectivo";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = new CustomerCashAdvanceViewModel();
            await LoadDropdowns(vm, loggedUser.Id);

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCashAdvanceViewModel vm)
        {
            ViewData["Title"] = "Avance de Efectivo";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var dto = new CashAdvanceDto
            {
                CreditCardNumber = vm.CreditCardNumber,
                DestinationAccountNumber = vm.DestinationAccountNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id
            };

            var validation = await _accountTransactionService.ValidateCashAdvanceAsync(dto);

            if (!validation.Success || validation.Data == null)
            {
                foreach (var message in validation.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            vm.CardHolderName = validation.Data.CardHolderName;
            vm.AvailableCredit = validation.Data.AvailableCredit;

            TempData["CreditCardNumber"] = vm.CreditCardNumber;
            TempData["DestinationAccountNumber"] = vm.DestinationAccountNumber;
            TempData["Amount"] = vm.Amount.ToString();
            TempData["CardHolderName"] = vm.CardHolderName;
            TempData["AvailableCredit"] = vm.AvailableCredit.ToString();

            return View(ConfirmView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var creditCardNumber = TempData["CreditCardNumber"]?.ToString();
            var destinationAccountNumber = TempData["DestinationAccountNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();

            if (string.IsNullOrWhiteSpace(creditCardNumber) ||
                string.IsNullOrWhiteSpace(destinationAccountNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un avance pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var dto = new CashAdvanceDto
            {
                CreditCardNumber = creditCardNumber,
                DestinationAccountNumber = destinationAccountNumber,
                Amount = amount,
                TellerId = loggedUser.Id
            };

            var result = await _accountTransactionService.ProcessCashAdvanceAsync(dto);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el avance de efectivo.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Avance de efectivo realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }

        private async Task LoadDropdowns(CustomerCashAdvanceViewModel vm, string customerId)
        {
            var dashboard = await _customerDashboardService.GetDashboardAsync(customerId);

            vm.CreditCards = dashboard.CreditCards
                .Select(c => new SelectListItem
                {
                    Value = c.CardNumber,
                    Text = $"{c.CardNumber} - Disponible: {(c.CreditLimit - c.CurrentDebit):C}"
                })
                .ToList();

            vm.DestinationAccounts = dashboard.SavingAccounts
                .Where(a => a.IsActive)
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();
        }
    }
}
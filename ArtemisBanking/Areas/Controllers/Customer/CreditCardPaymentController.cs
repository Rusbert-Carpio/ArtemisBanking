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
    public class CreditCardPaymentController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IAccountTransactionService _accountTransactionService;

        private const string CreateView = "~/Views/Areas/Customer/CreditCardPayment/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/CreditCardPayment/Confirm.cshtml";

        public CreditCardPaymentController(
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
            ViewData["Title"] = "Pago Tarjeta de Crédito";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = new CustomerCreditCardPaymentViewModel();
            await LoadDropdowns(vm, loggedUser.Id);

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCreditCardPaymentViewModel vm)
        {
            ViewData["Title"] = "Pago Tarjeta de Crédito";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var dto = new PayCreditCardDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                CreditCardNumber = vm.CreditCardNumber,
                Amount = vm.Amount,
                TellerId = loggedUser.Id
            };

            var validation = await _accountTransactionService.ValidateCreditCardPayment(dto);

            if (!validation.Success || validation.Data == null)
            {
                foreach (var message in validation.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            vm.CardHolderName = validation.Data.CardHolderName;
            vm.CurrentDebt = validation.Data.CurrentDebt;

            TempData["OriginAccountNumber"] = vm.OriginAccountNumber;
            TempData["CreditCardNumber"] = vm.CreditCardNumber;
            TempData["Amount"] = vm.Amount.ToString();
            TempData["CardHolderName"] = vm.CardHolderName;
            TempData["CurrentDebt"] = vm.CurrentDebt.ToString();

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
            var creditCardNumber = TempData["CreditCardNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(creditCardNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un pago pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var dto = new PayCreditCardDto
            {
                OriginAccountNumber = originAccountNumber,
                CreditCardNumber = creditCardNumber,
                Amount = amount,
                TellerId = loggedUser.Id
            };

            var result = await _accountTransactionService.ConfirmCreditCardPayment(dto);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el pago.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Pago de tarjeta realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }

        private async Task LoadDropdowns(CustomerCreditCardPaymentViewModel vm, string customerId)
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

            vm.CreditCards = dashboard.CreditCards
                .Select(c => new SelectListItem
                {
                    Value = c.CardNumber,
                    Text = $"{c.CardNumber} - Deuda: {c.CurrentDebit:C}"
                })
                .ToList();
        }
    }
}
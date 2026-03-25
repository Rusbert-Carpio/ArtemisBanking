using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class CashAdvanceController : Controller
    {
        private readonly ICustomerCashAdvanceService _customerCashAdvanceService;

        private const string CreateView = "~/Views/Areas/Customer/CashAdvance/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/CashAdvance/Confirm.cshtml";

        public CashAdvanceController(ICustomerCashAdvanceService customerCashAdvanceService)
        {
            _customerCashAdvanceService = customerCashAdvanceService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Avance de Efectivo";

            var vm = await _customerCashAdvanceService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCashAdvanceViewModel vm)
        {
            ViewData["Title"] = "Avance de Efectivo";

            if (!ModelState.IsValid)
            {
                await _customerCashAdvanceService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            var result = await _customerCashAdvanceService.ValidateAsync(vm);

            if (!result.Success || result.Data == null)
            {
                foreach (var message in result.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await _customerCashAdvanceService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            TempData["DestinationAccountNumber"] = result.Data.DestinationAccountNumber;
            TempData["CreditCardNumber"] = result.Data.CreditCardNumber;
            TempData["Amount"] = result.Data.Amount.ToString();
            TempData["CurrentDebit"] = result.Data.CurrentDebit.ToString();
            TempData["CreditLimit"] = result.Data.CreditLimit.ToString();
            TempData["InterestRateApplied"] = result.Data.InterestRateApplied.ToString();
            TempData["TotalDebtAfterAdvance"] = result.Data.TotalDebtAfterAdvance.ToString();

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Avance de Efectivo";

            var DestinationAccountNumber = TempData["DestinationAccountNumber"]?.ToString();
            var creditCardNumber = TempData["CreditCardNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();
            var currentDebitText = TempData["CurrentDebit"]?.ToString();
            var creditLimitText = TempData["CreditLimit"]?.ToString();
            var interestRateAppliedText = TempData["InterestRateApplied"]?.ToString();
            var totalDebtAfterAdvanceText = TempData["TotalDebtAfterAdvance"]?.ToString();

            if (string.IsNullOrWhiteSpace(DestinationAccountNumber) ||
                string.IsNullOrWhiteSpace(creditCardNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un avance pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var vm = new CustomerCashAdvanceViewModel
            {
                DestinationAccountNumber = DestinationAccountNumber,
                CreditCardNumber = creditCardNumber,
                Amount = amount,
                CurrentDebit = decimal.TryParse(currentDebitText, out decimal currentDebit) ? currentDebit : 0,
                CreditLimit = decimal.TryParse(creditLimitText, out decimal creditLimit) ? creditLimit : 0,
                InterestRateApplied = decimal.TryParse(interestRateAppliedText, out decimal interestRate) ? interestRate : 0,
                TotalDebtAfterAdvance = decimal.TryParse(totalDebtAfterAdvanceText, out decimal totalDebtAfterAdvance) ? totalDebtAfterAdvance : 0
            };

            var result = await _customerCashAdvanceService.ConfirmAsync(vm);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el avance de efectivo.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Avance de efectivo realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }
    }
}
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class CreditCardPaymentController : Controller
    {
        private readonly ICustomerCreditCardPaymentService _customerCreditCardPaymentService;

        private const string CreateView = "~/Views/Areas/Customer/CreditCardPayment/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/CreditCardPayment/Confirm.cshtml";

        public CreditCardPaymentController(ICustomerCreditCardPaymentService customerCreditCardPaymentService)
        {
            _customerCreditCardPaymentService = customerCreditCardPaymentService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Pago de Tarjeta";

            var vm = await _customerCreditCardPaymentService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerCreditCardPaymentViewModel vm)
        {
            ViewData["Title"] = "Pago de Tarjeta";

            if (!ModelState.IsValid)
            {
                await _customerCreditCardPaymentService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            var result = await _customerCreditCardPaymentService.ValidateAsync(vm);

            if (!result.Success || result.Data == null)
            {
                foreach (var message in result.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await _customerCreditCardPaymentService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            TempData["OriginAccountNumber"] = result.Data.OriginAccountNumber;
            TempData["CreditCardNumber"] = result.Data.CreditCardNumber;
            TempData["Amount"] = result.Data.Amount.ToString();
            TempData["CurrentDebit"] = result.Data.CurrentDebit.ToString();
            TempData["CreditLimit"] = result.Data.CreditLimit.ToString();
            TempData["CardHolderInfo"] = result.Data.CardHolderInfo;

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Pago de Tarjeta";

            var originAccountNumber = TempData["OriginAccountNumber"]?.ToString();
            var creditCardNumber = TempData["CreditCardNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();
            var currentDebitText = TempData["CurrentDebit"]?.ToString();
            var creditLimitText = TempData["CreditLimit"]?.ToString();
            var cardHolderInfo = TempData["CardHolderInfo"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(creditCardNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un pago pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var vm = new CustomerCreditCardPaymentViewModel
            {
                OriginAccountNumber = originAccountNumber,
                CreditCardNumber = creditCardNumber,
                Amount = amount,
                CurrentDebit = decimal.TryParse(currentDebitText, out decimal currentDebit) ? currentDebit : 0,
                CreditLimit = decimal.TryParse(creditLimitText, out decimal creditLimit) ? creditLimit : 0,
                CardHolderInfo = cardHolderInfo ?? string.Empty
            };

            var result = await _customerCreditCardPaymentService.ConfirmAsync(vm);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el pago.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Pago de tarjeta realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }
    }
}
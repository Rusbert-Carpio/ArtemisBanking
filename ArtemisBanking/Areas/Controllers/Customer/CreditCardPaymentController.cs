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

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(CustomerCreditCardPaymentViewModel vm)
        {
            ViewData["Title"] = "Confirmar Pago de Tarjeta";

            if (string.IsNullOrWhiteSpace(vm.OriginAccountNumber) ||
                string.IsNullOrWhiteSpace(vm.CreditCardNumber) ||
                vm.Amount <= 0)
            {
                TempData["ErrorMessage"] = "No se encontró un pago pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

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
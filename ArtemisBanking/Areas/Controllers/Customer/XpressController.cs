using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class XpressController : Controller
    {
        private readonly ICustomerXpressService _customerExpressService;

        private const string CreateView = "~/Views/Areas/Customer/Xpress/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/Xpress/Confirm.cshtml";
        public XpressController(ICustomerXpressService customerExpressService)
        {
            _customerExpressService = customerExpressService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Transferencia Express";

            var vm = await _customerExpressService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerXpressTransferViewModel vm)
        {
            ViewData["Title"] = "Transferencia Express";

            if (!ModelState.IsValid)
            {
                await _customerExpressService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            var result = await _customerExpressService.ValidateAsync(vm);

            if (!result.Success || result.Data == null)
            {
                foreach (var message in result.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await _customerExpressService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            TempData["OriginAccountNumber"] = result.Data.OriginAccountNumber;
            TempData["DestinationAccountNumber"] = result.Data.DestinationAccountNumber;
            TempData["DestinationAccountHolder"] = result.Data.DestinationAccountHolder;
            TempData["Amount"] = result.Data.Amount.ToString();

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Transferencia Express";

            var originAccountNumber = TempData["OriginAccountNumber"]?.ToString();
            var destinationAccountNumber = TempData["DestinationAccountNumber"]?.ToString();
            var destinationAccountHolder = TempData["DestinationAccountHolder"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(destinationAccountNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró una transferencia pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var vm = new CustomerXpressTransferViewModel
            {
                OriginAccountNumber = originAccountNumber,
                DestinationAccountNumber = destinationAccountNumber,
                DestinationAccountHolder = destinationAccountHolder ?? string.Empty,
                Amount = amount
            };

            var result = await _customerExpressService.ConfirmAsync(vm);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar la transferencia express.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Transferencia express realizada correctamente.";
            return RedirectToAction(nameof(Create));
        }
    }
}
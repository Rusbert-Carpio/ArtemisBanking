using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class TransferController : Controller
    {
        private readonly ICustomerTransferService _customerTransferService;

        private const string CreateView = "~/Views/Areas/Customer/Transfer/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/Transfer/Confirm.cshtml";

        public TransferController(ICustomerTransferService customerTransferService)
        {
            _customerTransferService = customerTransferService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Transferencia";

            var vm = await _customerTransferService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerTransferViewModel vm)
        {
            ViewData["Title"] = "Transferencia";

            if (!ModelState.IsValid)
            {
                await _customerTransferService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            var result = await _customerTransferService.ValidateAsync(vm);

            if (!result.Success || result.Data == null)
            {
                foreach (var message in result.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await _customerTransferService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            TempData["OriginAccountNumber"] = result.Data.OriginAccountNumber;
            TempData["DestinationAccountNumber"] = result.Data.DestinationAccountNumber;
            TempData["BeneficiaryName"] = result.Data.BeneficiaryName;
            TempData["Amount"] = result.Data.Amount.ToString();
            TempData["BeneficiaryId"] = result.Data.BeneficiaryId.ToString();

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Transferencia";

            var originAccountNumber = TempData["OriginAccountNumber"]?.ToString();
            var destinationAccountNumber = TempData["DestinationAccountNumber"]?.ToString();
            var beneficiaryName = TempData["BeneficiaryName"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();
            var beneficiaryIdText = TempData["BeneficiaryId"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(destinationAccountNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró una transferencia pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var vm = new CustomerTransferViewModel
            {
                OriginAccountNumber = originAccountNumber,
                DestinationAccountNumber = destinationAccountNumber,
                BeneficiaryName = beneficiaryName ?? string.Empty,
                Amount = amount,
                BeneficiaryId = int.TryParse(beneficiaryIdText, out int beneficiaryId) ? beneficiaryId : 0
            };

            var result = await _customerTransferService.ConfirmAsync(vm);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar la transferencia.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Transferencia realizada correctamente.";
            return RedirectToAction(nameof(Create));
        }
    }
}
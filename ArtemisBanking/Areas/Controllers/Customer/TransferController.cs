using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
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
    public class TransferController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IBeneficiaryService _beneficiaryService;
        private readonly IAccountTransactionService _accountTransactionService;

        private const string CreateView = "~/Views/Areas/Customer/Transfer/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/Transfer/Confirm.cshtml";

        public TransferController(
            IApplicationUserService applicationUserService,
            ICustomerDashboardService customerDashboardService,
            IBeneficiaryService beneficiaryService,
            IAccountTransactionService accountTransactionService)
        {
            _applicationUserService = applicationUserService;
            _customerDashboardService = customerDashboardService;
            _beneficiaryService = beneficiaryService;
            _accountTransactionService = accountTransactionService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Transferencia";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = new CustomerTransferViewModel();
            await LoadDropdowns(vm, loggedUser.Id);

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerTransferViewModel vm)
        {
            ViewData["Title"] = "Transferencia";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var beneficiaries = await _beneficiaryService.GetAllByCustomerIdAsync(loggedUser.Id);
            var selectedBeneficiary = beneficiaries.FirstOrDefault(x => x.Id == vm.BeneficiaryId);

            if (selectedBeneficiary == null)
            {
                ModelState.AddModelError(string.Empty, "Debes seleccionar un beneficiario válido.");
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                DestinationAccountNumber = selectedBeneficiary.AccountNumber.ToString(),
                Amount = vm.Amount,
                TellerId = loggedUser.Id
            };

            var validation = await _accountTransactionService.ValidateThirdPartyTransfer(dto);

            if (!validation.Success || validation.Data == null)
            {
                foreach (var message in validation.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            vm.DestinationAccountNumber = selectedBeneficiary.AccountNumber.ToString();
            vm.BeneficiaryName = validation.Data.DestinationAccountHolder;

            TempData["OriginAccountNumber"] = vm.OriginAccountNumber;
            TempData["DestinationAccountNumber"] = vm.DestinationAccountNumber;
            TempData["BeneficiaryName"] = vm.BeneficiaryName;
            TempData["Amount"] = vm.Amount.ToString();
            TempData["BeneficiaryId"] = vm.BeneficiaryId.ToString();

            return View(ConfirmView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Transferencia";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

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

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = originAccountNumber,
                DestinationAccountNumber = destinationAccountNumber,
                Amount = amount,
                TellerId = loggedUser.Id
            };

            var result = await _accountTransactionService.TransferToThirdPartyAsync(dto);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar la transferencia.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Transferencia realizada correctamente.";
            return RedirectToAction(nameof(Create));
        }

        private async Task LoadDropdowns(CustomerTransferViewModel vm, string customerId)
        {
            var dashboard = await _customerDashboardService.GetDashboardAsync(customerId);
            var beneficiaries = await _beneficiaryService.GetAllByCustomerIdAsync(customerId);

            vm.OriginAccounts = dashboard.SavingAccounts
                .Where(a => a.IsActive)
                .Select(a => new SelectListItem
                {
                    Value = a.AccountId.ToString(),
                    Text = $"{a.AccountId} - Balance: {a.Balance:C}"
                })
                .ToList();

            vm.Beneficiaries = beneficiaries
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = $"{b.AccountNumber} - {b.BeneficiaryFullName}"
                })
                .ToList();
        }
    }
}
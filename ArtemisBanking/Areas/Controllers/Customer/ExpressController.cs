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
    public class ExpressController : Controller
    {
        private readonly IApplicationUserService _applicationUserService;
        private readonly ICustomerDashboardService _customerDashboardService;
        private readonly IAccountTransactionService _accountTransactionService;

        private const string CreateView = "~/Views/Areas/Customer/Express/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/Express/Confirm.cshtml";

        public ExpressController(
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
            ViewData["Title"] = "Transferencia Express";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = new CustomerExpressTransferViewModel();
            await LoadDropdowns(vm, loggedUser.Id);

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerExpressTransferViewModel vm)
        {
            ViewData["Title"] = "Transferencia Express";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();
            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(vm, loggedUser.Id);
                return View(CreateView, vm);
            }

            var dto = new TransferToThirdPartyDto
            {
                OriginAccountNumber = vm.OriginAccountNumber,
                DestinationAccountNumber = vm.DestinationAccountNumber,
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

            vm.DestinationAccountHolder = validation.Data.DestinationAccountHolder;

            TempData["OriginAccountNumber"] = vm.OriginAccountNumber;
            TempData["DestinationAccountNumber"] = vm.DestinationAccountNumber;
            TempData["DestinationAccountHolder"] = vm.DestinationAccountHolder;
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
            var destinationAccountNumber = TempData["DestinationAccountNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();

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

            TempData["SuccessMessage"] = "Transferencia express realizada correctamente.";
            return RedirectToAction(nameof(Create));
        }

        private async Task LoadDropdowns(CustomerExpressTransferViewModel vm, string customerId)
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
        }
    }
}
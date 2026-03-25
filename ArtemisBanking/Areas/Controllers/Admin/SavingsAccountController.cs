using ArtemisBanking.Core.Aplication.Dtos.SavingsAccount;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.ICustomer;
using ArtemisBanking.Core.Aplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SavingsAccountController : Controller
    {
        private readonly ISavingsAccountService _savingsAccountService;
        private readonly IApplicationUserService _userService;
        private readonly ICustomerDebtService _customerDebtService;

        public SavingsAccountController(
            ISavingsAccountService savingsAccountService,
            IApplicationUserService userService,
            ICustomerDebtService customerDebtService)
        {
            _savingsAccountService = savingsAccountService;
            _userService = userService;
            _customerDebtService = customerDebtService;
        }

        private const string IndexView = "~/Views/Areas/Admin/SavingsAccount/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Admin/SavingsAccount/Create.cshtml";
        private const string EditView = "~/Views/Areas/Admin/SavingsAccount/Edit.cshtml";
        private const string DetailView = "~/Views/Areas/Admin/SavingsAccount/Detail.cshtml";
        private const string SelectCustomerView = "~/Views/Areas/Admin/SavingsAccount/SelectClient.cshtml";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var accounts = await _savingsAccountService.GetAllAsync();
                return View(IndexView, accounts);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(IndexView, new List<SavingsAccountDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> SelectCustomer()
        {
            var result = await _customerDebtService.GetCustomerDebtsAsync();

            ViewBag.Customers = result.Customers;
            ViewBag.CustomerDebts = result.CustomerDebts;
            ViewBag.SystemAverage = result.SystemAverage;

            return View(SelectCustomerView);
        }

        [HttpPost]
        public IActionResult SelectCustomer(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                TempData["Error"] = "Debe seleccionar un cliente.";
                return RedirectToAction(nameof(SelectCustomer));
            }

            return RedirectToAction(nameof(Create), new { customerId });
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var account = await _savingsAccountService.GetByIdAsync(id);
                return View(DetailView, account);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction(nameof(SelectCustomer));

            var customer = await _userService.GetByIdAsync(customerId);

            if (customer == null)
                return RedirectToAction(nameof(SelectCustomer));

            var vm = new SavingsAccountViewModel
            {
                CustomerId = customerId,
                CustomerFullName = $"{customer.FirstName} {customer.LastName}"
            };

            return View(CreateView, vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SavingsAccountViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(CreateView, vm);

            try
            {
                vm.AccountType = "Secondary";

                await _savingsAccountService.CreateAsync(vm);

                TempData["Success"] = "Cuenta de ahorro secundaria creada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(CreateView, vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var account = await _savingsAccountService.GetByIdAsync(id);

                var vm = new SavingsAccountViewModel
                {
                    Id = account.Id,
                    AccountNumber = account.AccountNumber,
                    CustomerId = account.CustomerId,
                    CustomerFullName = account.CustomerFullName,
                    AccountType = account.AccountType,
                    Status = account.Status,
                    Balance = account.Balance
                };

                return View(EditView, vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SavingsAccountViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(EditView, vm);

            try
            {
                await _savingsAccountService.UpdateAsync(vm);
                TempData["Success"] = "Cuenta actualizada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(EditView, vm);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _savingsAccountService.CancelAsync(id);
                TempData["Success"] = "Cuenta cancelada y saldo transferido a la cuenta principal.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            try
            {
                await _savingsAccountService.ChangeStatusAsync(id);
                TempData["Success"] = "Estado de la cuenta actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ReloadCustomers()
        {
            var customers = await _userService.GetAllActiveAsync();
            ViewBag.Customers = customers
                .Where(u => u.UserType == "Customer")
                .ToList();
        }
    }
}
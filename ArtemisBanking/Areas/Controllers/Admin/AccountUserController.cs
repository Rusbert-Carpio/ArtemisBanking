using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AccountUserController : Controller
    {
        private readonly IApplicationUserService _userService;
        private readonly ISavingsAccountService _savingsAccountService;

        public AccountUserController(
            IApplicationUserService userService,
            ISavingsAccountService savingsAccountService)
        {
            _userService = userService;
            _savingsAccountService = savingsAccountService;
        }
        private const string IndexView = "~/Views/Areas/Admin/AccountUser/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Admin/AccountUser/Create.cshtml";
        private const string EditView = "~/Views/Areas/Admin/AccountUser/Edit.cshtml";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var allUsers = await _userService.GetAllAsync();

            ViewBag.Tellers = allUsers.Where(u => u.UserType == "Teller").ToList();
            ViewBag.Customers = allUsers.Where(u => u.UserType == "Customer").ToList();
            ViewBag.Admins = allUsers.Where(u => u.UserType == "Admin").ToList();

            return View(IndexView);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View(CreateView, new ApplicationUserViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(ApplicationUserViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(CreateView, vm);

            try
            {
                await _userService.CreateUserAsync(vm);

                if (vm.UserType == "Customer")
                {
                    var newUser = await _userService.GetByUserNameAsync(vm.UserName);
                    await _savingsAccountService.CreateAsync(new SavingsAccountViewModel
                    {
                        CustomerId = newUser.Id,
                        AccountType = "Primary",
                        InitialDeposit = vm.InitialAmount,
                        CustomerFullName = $"{vm.FirstName} {vm.LastName}"
                    });
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(CreateView, vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);

                var vm = new ApplicationUserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Identification = user.Identification,
                    Email = user.Email,
                    UserName = user.UserName,
                    UserType = user.UserType,
                    IsActive = user.IsActive
                };

                return View(EditView, vm);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ApplicationUserViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(EditView, vm);

            try
            {
                await _userService.UpdateUserAsync(vm);
                if (vm.UserType == "Customer" && vm.AdditionalAmount > 0)
                {
                    var accounts = await _savingsAccountService.GetByCustomerIdAsync(vm.Id);
                    var primaryAccount = accounts.FirstOrDefault(a => a.AccountType == "Primary");

                    if (primaryAccount != null)
                    {
                        await _savingsAccountService.UpdateAsync(new SavingsAccountViewModel
                        {
                            Id = primaryAccount.Id,
                            AdditionalDeposit = vm.AdditionalAmount
                        });
                    }
                }

                TempData["Success"] = "Usuario actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(EditView, vm);
            }
        }


        [HttpPost]
        public async Task<IActionResult> ChangeStatus(string id)
        {
            try
            {
                await _userService.ChangeStatusAsync(id);
                TempData["Success"] = "Estado actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
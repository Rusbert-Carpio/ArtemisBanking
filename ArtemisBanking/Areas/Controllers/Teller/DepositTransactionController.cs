using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.Deposit;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class DepositTransactionController : Controller
    {
        private readonly IAccountTransactionService _transactionService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string IndexView = "~/Views/Areas/Teller/DepositTransaction/Index.cshtml";
        private const string ConfirmView = "~/Views/Areas/Teller/DepositTransaction/Confirm.cshtml";

        public DepositTransactionController(UserManager<ApplicationUser> userManager,
            IMapper mapper,
            IAccountTransactionService transactionService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _transactionService = transactionService;
        }

        private async Task<ApplicationUser?> GetUserSession()
            => await _userManager.GetUserAsync(User);

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var teller = await GetUserSession();

            return View(IndexView, new DepositTransactionViewModel
            {
                TellerId = teller?.Id ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(DepositTransactionViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(IndexView, vm);

            var teller = await GetUserSession();
            vm.TellerId = teller?.Id ?? "";

            try
            {
                var dto = _mapper.Map<CashTransactionDto>(vm);
                var confirmation = await _transactionService.ValidateDeposit(dto);

                return View(ConfirmView, new ConfirmDepositViewModel
                {
                    AccountNumber = vm.AccountNumber,
                    Amount = vm.Amount,
                    TellerId = vm.TellerId,
                    CustomerName = confirmation.CustomerName
                });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessages"] = ex.Message;
                return View(IndexView, vm);
            }
        }

        [HttpPost]
        [ActionName("Confirm")]
        public async Task<IActionResult> ConfirmPost(ConfirmDepositViewModel vm)
        {
            try
            {
                var dto = _mapper.Map<CashTransactionDto>(vm);
                await _transactionService.ConfirmDeposit(dto);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessages"] = ex.Message;
                return View(ConfirmView, vm);
            }
        }
    }
}
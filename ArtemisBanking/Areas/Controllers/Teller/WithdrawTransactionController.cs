using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CashTransaction;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class WithdrawTransactionController : Controller
    {
        private readonly IAccountTransactionService _transactionService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string IndexView = "~/Views/Areas/Teller/WithdrawTransaction/Index.cshtml";
        private const string ConfirmView = "~/Views/Areas/Teller/WithdrawTransaction/Confirm.cshtml";

        public WithdrawTransactionController(UserManager<ApplicationUser> userManager,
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

            return View(IndexView, new CashTransactionViewModel
            {
                TellerId = teller?.Id ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(CashTransactionViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(IndexView, vm);

            var teller = await GetUserSession();
            vm.TellerId = teller?.Id ?? "";

            try
            {
                var dto = _mapper.Map<CashTransactionDto>(vm);
                var confirmation = await _transactionService.ValidateWithdraw(dto);

                return View(ConfirmView, new ConfirmCashTransactionViewModel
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
        public async Task<IActionResult> ConfirmPost(ConfirmCashTransactionViewModel vm)
        {
            try
            {
                var dto = _mapper.Map<CashTransactionDto>(vm);
                await _transactionService.ConfirmWithdraw(dto);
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
using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.Loan;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.Loan;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class LoanTransactionController : Controller
    {
        private readonly IAccountTransactionService _transactionService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string IndexView = "~/Views/Areas/Teller/LoanTransaction/Index.cshtml";
        private const string ConfirmView = "~/Views/Areas/Teller/LoanTransaction/Confirm.cshtml";

        public LoanTransactionController(UserManager<ApplicationUser> userManager,
            IMapper mapper,
            IAccountTransactionService transactionService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(IndexView, new PayLoanInstallmentViewModel { });
        }

        [HttpPost]
        public async Task<IActionResult> Index(PayLoanInstallmentViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(IndexView, vm);

            try
            {
                var dto = _mapper.Map<PayLoanInstallmentDto>(vm);
                var confirmation = await _transactionService.ValidateLoanPayment(dto);

                return View(ConfirmView, new ConfirmLoanPaymentViewModel
                {
                    OriginAccountNumber = vm.OriginAccountNumber,
                    LoanNumber = vm.LoanNumber,
                    Amount = vm.Amount,
                    LoanHolderName = confirmation.LoanHolderName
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
        public async Task<IActionResult> ConfirmPost(ConfirmLoanPaymentViewModel vm)
        {
            try
            {

                var dto = new PayLoanInstallmentDto
                {
                    amount = vm.Amount,
                    loanNumber = vm.LoanNumber ?? "",
                    OriginAccountNumber = vm.OriginAccountNumber ?? ""
                };

                await _transactionService.PayLoanAsync(dto);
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
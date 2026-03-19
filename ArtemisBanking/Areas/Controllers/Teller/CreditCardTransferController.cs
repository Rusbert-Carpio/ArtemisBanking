using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.CreditCard;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.CreditCard;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class CreditCardTransferController : Controller
    {
        private readonly IAccountTransactionService _transactionService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string IndexView = "~/Views/Areas/Teller/CreditCardTransfer/Index.cshtml";
        private const string ConfirmView = "~/Views/Areas/Teller/CreditCardTransfer/Confirm.cshtml";

        public CreditCardTransferController(UserManager<ApplicationUser> userManager,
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

            return View(IndexView, new PayCreditCardViewModel
            {
                TellerId = teller?.Id ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(PayCreditCardViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(IndexView, vm);

            try
            {
                var dto = _mapper.Map<PayCreditCardDto>(vm);
                var confirmation = await _transactionService.ValidateCreditCardPayment(dto);

                return View(ConfirmView, new CreditCardPaymentConfirmationViewModel
                {
                    CardHolderName = confirmation.CardHolderName,
                    CurrentDebt = confirmation.CurrentDebt,
                    AmountToPay = vm.Amount,
                    CreditCardNumber = vm.CreditCardNumber,
                    OriginAccountNumber = vm.OriginAccountNumber,
                    TellerId = vm.TellerId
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
        public async Task<IActionResult> ConfirmPost(CreditCardPaymentConfirmationViewModel vm)
        {
            try
            {
                var dto = new PayCreditCardDto
                {
                    CreditCardNumber = vm.CreditCardNumber,
                    Amount = vm.AmountToPay,
                    TellerId = vm.TellerId,
                    OriginAccountNumber = vm.OriginAccountNumber
                };

                await _transactionService.ConfirmCreditCardPayment(dto);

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
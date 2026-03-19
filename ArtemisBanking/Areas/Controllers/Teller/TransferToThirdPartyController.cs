using ArtemisBanking.Core.Aplication.Dtos.AccountTransaction.TransferToThird;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels.TellerView.TransferToThirdParty;
using ArtemisBanking.Infrastructure.Identity.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Teller
{
    [Area("Teller")]
    [Authorize(Roles = "Teller")]
    public class TransferToThirdPartyController : Controller
    {
        private readonly IAccountTransactionService _transactionService;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        private const string IndexView = "~/Views/Areas/Teller/TransferToThirdParty/Index.cshtml";
        private const string ConfirmView = "~/Views/Areas/Teller/TransferToThirdParty/Confirm.cshtml";

        public TransferToThirdPartyController(UserManager<ApplicationUser> userManager,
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

            return View(IndexView, new TransferToThirdPartyViewModel
            {
                TellerId = teller?.Id ?? ""
            });
        }

        [HttpPost]
        public async Task<IActionResult> Index(TransferToThirdPartyViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(IndexView, vm);

            var teller = await GetUserSession();
            vm.TellerId = teller?.Id ?? "";

            try
            {
                var dto = _mapper.Map<TransferToThirdPartyDto>(vm);
                var confirmation = await _transactionService.ValidateThirdPartyTransfer(dto);

                return View(ConfirmView, new ConfirmTransferToThirdPartyViewModel
                {
                    OriginAccountNumber = vm.OriginAccountNumber,
                    DestinationAccountNumber = vm.DestinationAccountNumber,
                    Amount = vm.Amount,
                    TellerId = vm.TellerId,
                    DestinationAccountHolder = confirmation.DestinationAccountHolder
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
        public async Task<IActionResult> ConfirmPost(ConfirmTransferToThirdPartyViewModel vm)
        {
            try
            {
                var dto = _mapper.Map<TransferToThirdPartyDto>(vm);
                await _transactionService.TransferToThirdPartyAsync(dto);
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
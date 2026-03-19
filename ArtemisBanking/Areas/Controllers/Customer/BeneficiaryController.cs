using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class BeneficiaryController : Controller
    {
        private readonly IBeneficiaryService _beneficiaryService;
        private readonly IApplicationUserService _applicationUserService;

        private const string IndexView = "~/Views/Areas/Customer/Beneficiary/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Customer/Beneficiary/Create.cshtml";

        public BeneficiaryController(
            IBeneficiaryService beneficiaryService,
            IApplicationUserService applicationUserService)
        {
            _beneficiaryService = beneficiaryService;
            _applicationUserService = applicationUserService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Beneficiarios";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var vm = await _beneficiaryService.GetAllByCustomerIdAsync(loggedUser.Id);

            return View(IndexView, vm);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Nuevo Beneficiario";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, new SaveBeneficiaryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaveBeneficiaryViewModel vm)
        {
            ViewData["Title"] = "Nuevo Beneficiario";

            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            if (!ModelState.IsValid)
                return View(CreateView, vm);

            var error = await _beneficiaryService.AddAsync(vm, loggedUser.Id);

            if (!string.IsNullOrWhiteSpace(error))
            {
                ModelState.AddModelError(string.Empty, error);
                return View(CreateView, vm);
            }

            TempData["SuccessMessage"] = "Beneficiario agregado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var loggedUser = await _applicationUserService.GetLoggedUserAsync();

            if (loggedUser == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            var deleted = await _beneficiaryService.DeleteAsync(id, loggedUser.Id);

            TempData["SuccessMessage"] = deleted
                ? "Beneficiario eliminado correctamente."
                : "No fue posible eliminar el beneficiario.";

            return RedirectToAction(nameof(Index));
        }
    }
}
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

        private const string IndexView = "~/Views/Areas/Customer/Beneficiary/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Customer/Beneficiary/Create.cshtml";

        public BeneficiaryController(IBeneficiaryService beneficiaryService)
        {
            _beneficiaryService = beneficiaryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Beneficiarios";

            var vm = await _beneficiaryService.GetAllAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(IndexView, vm);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Nuevo Beneficiario";

            var vm = await _beneficiaryService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaveBeneficiaryViewModel vm)
        {
            ViewData["Title"] = "Nuevo Beneficiario";

            if (!ModelState.IsValid)
                return View(CreateView, vm);

            var error = await _beneficiaryService.AddAsync(vm);

            if (error == "Usuario no autenticado.")
                return RedirectToAction("Logout", "Login", new { area = "" });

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
            var deleted = await _beneficiaryService.DeleteAsync(id);

            if (deleted == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            TempData["SuccessMessage"] = deleted.Value
                ? "Beneficiario eliminado correctamente."
                : "No fue posible eliminar el beneficiario.";

            return RedirectToAction(nameof(Index));
        }
    }
}
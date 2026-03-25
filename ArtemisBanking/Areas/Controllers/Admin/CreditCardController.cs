using ArtemisBanking.Core.Aplication.Dtos.CreditCard;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.ICustomer;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CreditCardController : Controller
    {
        private readonly ICreditCardService _creditCardService;
        private readonly IApplicationUserService _userService;
        private readonly ICustomerDebtService _customerDebtService;

        public CreditCardController(
            ICreditCardService creditCardService,
            IApplicationUserService userService,
            ICustomerDebtService customerDebtService)
        {
            _creditCardService = creditCardService;
            _userService = userService;
            _customerDebtService = customerDebtService;
        }

        private const string IndexView = "~/Views/Areas/Admin/CreditCard/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Admin/CreditCard/Create.cshtml";
        private const string EditView = "~/Views/Areas/Admin/CreditCard/Edit.cshtml";
        private const string DetailView = "~/Views/Areas/Admin/CreditCard/Detail.cshtml";
        private const string PayView = "~/Views/Areas/Admin/CreditCard/Pay.cshtml";
        private const string SelectClientView = "~/Views/Areas/Admin/CreditCard/SelectClient.cshtml";
        private const string CancelView = "~/Views/Areas/Admin/CreditCard/Cancel.cshtml";



        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var cards = await _creditCardService.GetAllAsync();
                return View(IndexView, cards);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(IndexView, new List<CreditCardDto>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var result = await _customerDebtService.GetCustomerDebtsAsync();

            ViewBag.Customers = result.Customers;
            ViewBag.CustomerDebts = result.CustomerDebts;
            ViewBag.SystemAverage = result.SystemAverage;

            return View(SelectClientView);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                TempData["Error"] = "Debe seleccionar un cliente.";
                return RedirectToAction(nameof(Create));
            }

            return RedirectToAction(nameof(AssignCard),
                new { customerId });
        }

        [HttpGet]
        public async Task<IActionResult> AssignCard(string customerId)
        {
            try
            {
                var customer = await _userService.GetByIdAsync(customerId);
                if (customer == null)
                    return RedirectToAction(nameof(Create));

                var vm = new CreditCardViewModel
                {
                    CustomerId = customerId,
                    CustomerFullName = $"{customer.FirstName} {customer.LastName}"
                };

                return View(CreateView, vm);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Create));
            }
        }

        [HttpPost]
        public async Task<IActionResult> AssignCard(CreditCardViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(CreateView, vm);

            try
            {
                var result = await _creditCardService.CreateAsync(vm);

                TempData["Success"] = $"Tarjeta creada exitosamente. " +
                                      $"Número: {result.CardNumber} | " +
                                      $"CVC: {result.CvcPlain} | " +
                                      $"Vence: {result.ExpirationDate}";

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
                var card = await _creditCardService.GetByIdAsync(id);

                var vm = new CreditCardViewModel
                {
                    Id = card.Id,
                    CustomerId = card.CustomerId,
                    CreditLimit = card.CreditLimit,
                    Status = card.Status,
                    CutDay = card.CutDay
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
        public async Task<IActionResult> Edit(CreditCardViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(EditView, vm);

            try
            {
                await _creditCardService.UpdateCreditLimitAsync(vm.Id!.Value, vm.CreditLimit, vm.CutDay);
                TempData["Success"] = "Límite de crédito actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(EditView, vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var card = await _creditCardService.GetByIdAsync(id);
                return View(CancelView, card);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, bool confirm)
        {
            try
            {
                await _creditCardService.CancelAsync(id);
                TempData["Success"] = "Tarjeta cancelada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            try
            {
                var card = await _creditCardService.GetByIdAsync(id);
                return View(DetailView, card);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Pay(int id)
        {
            try
            {
                var card = await _creditCardService.GetByIdAsync(id);
                return View(PayView, card);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Pay(int id, decimal amount)
        {
            try
            {
                await _creditCardService.PayAsync(id, amount);
                TempData["Success"] = "Pago registrado exitosamente.";
                return RedirectToAction(nameof(Detail), new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Pay), new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProcessCut(int id)
        {
            try
            {
                await _creditCardService.ProcessCutAsync(id);
                TempData["Success"] = "Corte procesado exitosamente.";
                return RedirectToAction(nameof(Detail), new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Detail), new { id });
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
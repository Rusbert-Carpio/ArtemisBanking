using ArtemisBanking.Core.Aplication.Dtos.Loan;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.Interfaces.ICustomer;
using ArtemisBanking.Core.Aplication.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class LoanController : Controller
    {
        private readonly ILoanService _loanService;
        private readonly IApplicationUserService _userService;
        private readonly ICustomerDebtService _customerDebtService;

        public LoanController(
            ILoanService loanService,
            IApplicationUserService userService,
            ICustomerDebtService customerDebtService)
        {
            _loanService = loanService;
            _userService = userService;
            _customerDebtService = customerDebtService;
        }

        private const string IndexView = "~/Views/Areas/Admin/Loan/Index.cshtml";
        private const string CreateView = "~/Views/Areas/Admin/Loan/Create.cshtml";
        private const string EditView = "~/Views/Areas/Admin/Loan/Edit.cshtml";
        private const string DetailView = "~/Views/Areas/Admin/Loan/Detail.cshtml";
        private const string PayView = "~/Views/Areas/Admin/Loan/Pay.cshtml";
        private const string SelectCustomerView = "~/Views/Areas/Admin/Loan/SelectClient.cshtml";

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var loans = await _loanService.GetAllAsync();
                return View(IndexView, loans);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(IndexView, new List<LoanDto>());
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
                var loan = await _loanService.GetByIdAsync(id);
                var installments = await _loanService.GetInstallmentsAsync(id);

                ViewBag.Installments = installments;
                return View(DetailView, loan);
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

            var vm = new LoanViewModel
            {
                CustomerId = customerId,
                CustomerFullName = $"{customer.FirstName} {customer.LastName}"
            };

            return View(CreateView, vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoanViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(CreateView, vm);
            }

            try
            {
                // Control de alto riesgo antes de crear
                var riskCheck = await _loanService.CheckHighRiskAsync(
                    vm.CustomerId, vm.Capital, vm.InterestRate, vm.TermInMonths);

                // Si hay riesgo y el admin no confirmó → mostrar advertencia
                if ((riskCheck.IsHighRiskByCurrentDebt || riskCheck.IsHighRiskAfterLoan)
                    && !vm.AdminConfirmedHighRisk)
                {
                    vm.IsHighRisk = true;
                    vm.SystemAverageDebt = riskCheck.SystemAverageDebt;

                    if (riskCheck.IsHighRiskByCurrentDebt)
                        ModelState.AddModelError(string.Empty,
                            $"⚠️ Cliente de alto riesgo. Su deuda actual " +
                            $"(RD${riskCheck.ClientCurrentDebt:N2}) supera el promedio del sistema " +
                            $"(RD${riskCheck.SystemAverageDebt:N2}). Confirme para continuar.");
                    else
                        ModelState.AddModelError(string.Empty,
                            $"⚠️ Este préstamo pondría al cliente en alto riesgo. " +
                            $"La deuda resultante superaría el promedio del sistema " +
                            $"(RD${riskCheck.SystemAverageDebt:N2}). Confirme para continuar.");

                    return View(CreateView, vm);
                }

                await _loanService.CreateAsync(vm);
                TempData["Success"] = "Préstamo creado exitosamente.";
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
                var loan = await _loanService.GetByIdAsync(id);

                var vm = new LoanViewModel
                {
                    Id = loan.Id,
                    CustomerId = loan.CustomerId,
                    Capital = loan.Capital,
                    TermInMonths = loan.TermInMonths,
                    InterestRate = loan.InterestRate,
                    Status = loan.Status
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
        public async Task<IActionResult> Edit(LoanViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(EditView, vm);

            try
            {
                await _loanService.UpdateInterestRateAsync(vm.Id!.Value, vm.InterestRate);
                TempData["Success"] = "Tasa de interés actualizada y cuotas recalculadas exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(EditView, vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Pay(int id)
        {
            try
            {
                var loan = await _loanService.GetByIdAsync(id);
                var installments = await _loanService.GetInstallmentsAsync(id);

                // Próxima cuota pendiente
                var nextInstallment = installments
                    .FirstOrDefault(i => !i.IsPaid);

                ViewBag.Installments = installments;
                ViewBag.NextInstallment = nextInstallment;

                return View(PayView, loan);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Pay(int id, decimal paymentAmount)
        {
            try
            {
                await _loanService.PayInstallmentAsync(id, paymentAmount);
                TempData["Success"] = "Pago registrado exitosamente.";
                return RedirectToAction(nameof(Detail), new { id });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Pay), new { id });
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
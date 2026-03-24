using ArtemisBanking.Core.Aplication.Interfaces.Services;
using ArtemisBanking.Core.Aplication.ViewModels.CustomerView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Areas.Controllers.Customer
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class LoanPaymentController : Controller
    {
        private readonly ICustomerLoanPaymentService _customerLoanPaymentService;

        private const string CreateView = "~/Views/Areas/Customer/LoanPayment/Create.cshtml";
        private const string ConfirmView = "~/Views/Areas/Customer/LoanPayment/Confirm.cshtml";

        public LoanPaymentController(ICustomerLoanPaymentService customerLoanPaymentService)
        {
            _customerLoanPaymentService = customerLoanPaymentService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Pago de Préstamo";

            var vm = await _customerLoanPaymentService.GetCreateViewModelAsync();

            if (vm == null)
                return RedirectToAction("Logout", "Login", new { area = "" });

            return View(CreateView, vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerLoanPaymentViewModel vm)
        {
            ViewData["Title"] = "Pago de Préstamo";

            if (!ModelState.IsValid)
            {
                await _customerLoanPaymentService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            var result = await _customerLoanPaymentService.ValidateAsync(vm);

            if (!result.Success || result.Data == null)
            {
                foreach (var message in result.Messages)
                    ModelState.AddModelError(string.Empty, message);

                await _customerLoanPaymentService.PopulateOptionsAsync(vm);
                return View(CreateView, vm);
            }

            TempData["OriginAccountNumber"] = result.Data.OriginAccountNumber;
            TempData["LoanNumber"] = result.Data.LoanNumber;
            TempData["Amount"] = result.Data.Amount.ToString();
            TempData["Capital"] = result.Data.Capital.ToString();
            TempData["MonthlyMayment"] = result.Data.MonthlyMayment.ToString();
            TempData["TermInMonths"] = result.Data.TermInMonths.ToString();
            TempData["InterestRate"] = result.Data.InterestRate.ToString();
            TempData["TotalAmountToPay"] = result.Data.TotalAmountToPay.ToString();
            TempData["LoanStatus"] = result.Data.LoanStatus;

            return View(ConfirmView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm()
        {
            ViewData["Title"] = "Confirmar Pago de Préstamo";

            var originAccountNumber = TempData["OriginAccountNumber"]?.ToString();
            var loanNumber = TempData["LoanNumber"]?.ToString();
            var amountText = TempData["Amount"]?.ToString();
            var capitalText = TempData["Capital"]?.ToString();
            var monthlyMaymentText = TempData["MonthlyMayment"]?.ToString();
            var termInMonthsText = TempData["TermInMonths"]?.ToString();
            var interestRateText = TempData["InterestRate"]?.ToString();
            var totalAmountToPayText = TempData["TotalAmountToPay"]?.ToString();
            var loanStatus = TempData["LoanStatus"]?.ToString();

            if (string.IsNullOrWhiteSpace(originAccountNumber) ||
                string.IsNullOrWhiteSpace(loanNumber) ||
                string.IsNullOrWhiteSpace(amountText) ||
                !decimal.TryParse(amountText, out decimal amount))
            {
                TempData["ErrorMessage"] = "No se encontró un pago pendiente de confirmar.";
                return RedirectToAction(nameof(Create));
            }

            var vm = new CustomerLoanPaymentViewModel
            {
                OriginAccountNumber = originAccountNumber,
                LoanNumber = loanNumber,
                Amount = amount,
                Capital = decimal.TryParse(capitalText, out decimal capital) ? capital : 0,
                MonthlyMayment = decimal.TryParse(monthlyMaymentText, out decimal monthlyMayment) ? monthlyMayment : 0,
                TermInMonths = int.TryParse(termInMonthsText, out int termInMonths) ? termInMonths : 0,
                InterestRate = decimal.TryParse(interestRateText, out decimal interestRate) ? interestRate : 0,
                TotalAmountToPay = decimal.TryParse(totalAmountToPayText, out decimal totalAmountToPay) ? totalAmountToPay : 0,
                LoanStatus = loanStatus ?? string.Empty
            };

            var result = await _customerLoanPaymentService.ConfirmAsync(vm);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Messages.FirstOrDefault() ?? "No se pudo completar el pago del préstamo.";
                return RedirectToAction(nameof(Create));
            }

            TempData["SuccessMessage"] = "Pago de préstamo realizado correctamente.";
            return RedirectToAction(nameof(Create));
        }
    }
}
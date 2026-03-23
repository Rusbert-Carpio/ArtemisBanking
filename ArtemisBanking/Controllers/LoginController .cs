using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Application.Dtos.User;
using ArtemisBanking.Core.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    public class LoginController : Controller
    {
        private readonly IApplicationUserService _userService;
        private readonly IAccountServiceForWebApp _accountService;

        public LoginController(
            IApplicationUserService userService,
            IAccountServiceForWebApp accountService)
        {
            _userService = userService;
            _accountService = accountService;
        }


        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToRoleHome();

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var response = await _accountService.AuthenticateAsync(
                new LoginRequestDto
                {
                    UserName = vm.UserName,
                    Password = vm.Password
                });

            if (response.HasError)
            {
                response.Errors.ForEach(e => ModelState.AddModelError(string.Empty, e));
                return View(vm);
            }

            return RedirectToRoleHome();
        }


        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOutAsync();
            return RedirectToAction("Index", "Login");
        }


        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (User.Identity.IsAuthenticated)
                return RedirectToRoleHome();

            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _userService.RequestPasswordResetAsync(vm.UserName);
                ViewBag.Message = "Si el usuario existe, recibirás un correo con el enlace para restablecer tu contraseña.";
                return View(vm);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }


        [HttpGet]
        public IActionResult ResetPassword(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return RedirectToAction("Index");

            return View(new ResetPasswordViewModel
            {
                UserId = userId,
                Token = token
            });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                await _userService.ResetPasswordAsync(vm);
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ActivateAccount(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return RedirectToAction("Index");

            try
            {
                await _userService.ActivateAccountAsync(userId, token);
                ViewBag.Success = "Tu cuenta ha sido activada exitosamente. Ya puedes iniciar sesión.";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("~/Views/Login/ActivateAccount.cshtml");
        }


        private IActionResult RedirectToRoleHome()
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            if (User.IsInRole("Teller"))
                return RedirectToAction("Index", "Home", new { area = "Teller" });

            if (User.IsInRole("Customer"))
                return RedirectToAction("Index", "Home", new { area = "Customer" });

            return RedirectToAction("Logout");
        }
    }
}
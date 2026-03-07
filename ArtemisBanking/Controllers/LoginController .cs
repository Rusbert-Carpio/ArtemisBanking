using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    public class LoginController : Controller
    {
        private readonly IApplicationUserService _userService;

        public LoginController(IApplicationUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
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

            try
            {
                var user = await _userService.LoginAsync(vm);
                return RedirectToRoleHome();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _userService.LogoutAsync();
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
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Index");

            return View(new ResetPasswordViewModel { Token = token });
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
        public async Task<IActionResult> ActivateAccount(string token)
        {
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Index");

            try
            {
                await _userService.ActivateAccountAsync(token);
                ViewBag.Message = "Tu cuenta ha sido activada exitosamente. Ya puedes iniciar sesión.";
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View();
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

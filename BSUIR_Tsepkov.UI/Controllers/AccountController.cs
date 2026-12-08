using BSUIR_Tsepkov.UI.Models;
using BSUIR_Tsepkov.UI.Services.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Tsepkov.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // Вход через страницу Keycloak
        public IActionResult Login(string? returnUrl = null)
        {
            var redirect = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Home");
            return Challenge(new AuthenticationProperties { RedirectUri = redirect },
                OpenIdConnectDefaults.AuthenticationScheme);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") });
            return new EmptyResult();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var (result, errorMessage) = await _authService.RegisterUserAsync(user.Email, user.Password, user.Avatar);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                return View(user);
            }

            // После регистрации пользователь входит через Keycloak
            return RedirectToAction(nameof(Login));
        }
    }
}

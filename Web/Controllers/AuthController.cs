using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Services.Services.Contracts;
using Services.ViewModels.AuthVMs;
using Web.Authentication;
using Web.PageViewModels;

namespace Web.Controllers
{
    [AllowAnonymous]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginPageVM());
        }

        [HttpPost]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> Login([FromForm(Name = nameof(LoginPageVM.LoginPost))] LoginPostVM loginVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(new LoginPageVM(loginVM));
            }

            return Result(await _authService.Login(loginVM),
                () => RedirectToAction(nameof(HomeController.Index), "Home"),
                () => View(new LoginPageVM(loginVM)));
        }

        [HttpGet]
        public IActionResult BkspId()
        {
            return Challenge(new AuthenticationProperties { RedirectUri = Url.Action(nameof(HomeController.Index), "Home") }, BkspIdDefaults.Scheme);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            return await Logout(new LogoutPostVM());
        }

        [HttpPost]
        public async Task<IActionResult> Logout(LogoutPostVM logoutVM)
        {
            await _authService.Logout();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult PasswordLink()
        {
            return View(new PasswordLinkPageVM());
        }

        [HttpPost]
        [EnableRateLimiting(RateLimitPolicies.Auth)]
        public async Task<IActionResult> PasswordLink([FromForm(Name = nameof(PasswordLinkPageVM.PasswordLinkPost))] PasswordLinkPostVM passwordLinkVM, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(new PasswordLinkPageVM(passwordLinkVM));
            }

            return Result(await _authService.SendPasswordLink(passwordLinkVM, CreateSetPasswordLink, cancellationToken),
                () => View(new PasswordLinkPageVM(passwordLinkVM) { IsSent = true }),
                () => View(new PasswordLinkPageVM(passwordLinkVM)));
        }

        [HttpGet]
        public IActionResult SetPassword(int userId, string token)
        {
            return View(new SetPasswordPageVM(new SetPasswordPostVM { UserId = userId, Token = token }));
        }

        [HttpPost]
        public async Task<IActionResult> SetPassword([FromForm(Name = nameof(SetPasswordPageVM.SetPasswordPost))] SetPasswordPostVM setPasswordVM)
        {
            if (!ModelState.IsValid)
            {
                return View(new SetPasswordPageVM(setPasswordVM));
            }

            return Result(await _authService.SetPassword(setPasswordVM),
                () => RedirectToAction(nameof(Login)),
                () => View(new SetPasswordPageVM(setPasswordVM)));
        }

        private string CreateSetPasswordLink(int userId, string token)
        {
            return Url.Action(nameof(SetPassword), "Auth", new { userId, token }, Request.Scheme);
        }
    }
}

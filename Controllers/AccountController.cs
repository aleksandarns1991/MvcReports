using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.V4.Pages.Account.Internal;
using Microsoft.AspNetCore.Mvc;
using MvcReports.Models;
using MvcReports.Services;
using MvcReports.ViewModels;

namespace MvcReports.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName!);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "User not found!");
                return View(model);
            }

            var status = await _signInManager.PasswordSignInAsync(user, model.Password!, isPersistent: false, false);

            if (!status.Succeeded)
            {
                if (status.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account is locked out.");
                }
                else if (status.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "User is not allowed to log in.");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Incorrect credentials.");
                }

                return View(model);
            }

            return RedirectToAction(nameof(Index), nameof(Report));
        }

        [AllowAnonymous]    
        public IActionResult Register()
        {
            return View(); 
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                LicenceID = model.LicenceID,
                Email = model.Email
            };

            var status = await _userManager.CreateAsync(user,model.Password!);

            if (!status.Succeeded)
            {
                foreach(var error in status.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View(model);
            }

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View(); 
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); 
            }

            var user = await _userManager.FindByEmailAsync(model.Email!);    

            if (user == null)
            {
                return View(nameof(ForgotPasswordConfirmation));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = Url.ActionLink("ResetPassword", "Account", new { token, model.Email },HttpContext.Request.Scheme);
            var content = $"You can reset your password <a href='{resetLink}'> here. </a>";

            var sent = await _emailService.SendMailAsync(model.Email, "Reset password", content);

            if (!sent)
            {
                var error = new EmailErrorViewModel(_emailService.ErrorMessage);
                return View("EmailError", error);
            }

            return View(nameof(ForgotPasswordConfirmation));
        }

        [AllowAnonymous]
        public IActionResult ResetPassword(string? token,string? email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                return View("Error");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email!);

            if (user == null)
            {
                return NotFound();
            }

            var status = await _userManager.ResetPasswordAsync(user, model.Token!, model.Password!);

            if (!status.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Password reset has failed!");
                return View(model); 
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
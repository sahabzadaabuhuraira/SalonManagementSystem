using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalonManagementSystem.Models;

namespace SalonManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
                if (isPasswordValid)
                {
                    await _signInManager.SignOutAsync();
                    await _signInManager.SignInAsync(user, model.RememberMe);

                    var isManager = await _userManager.IsInRoleAsync(user, "Manager");
                    var isReceptionist = await _userManager.IsInRoleAsync(user, "Receptionist");

                    if (isManager)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                    if (isReceptionist)
                    {
                        return RedirectToAction("Index", "Appointments");
                    }

                }
            }

            ModelState.AddModelError(string.Empty, "Invalid login email or password.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }
    }
}
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MozaicMVC.Models;
using MozaicMVC.ViewModels;
using System.Threading.Tasks;

namespace MozaicMVC.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Register(RegisterVM vm)
        {
            return Ok();
        }


        public async Task<IActionResult> CreateRoles()
        {
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Admin" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Member" });
            await _roleManager.CreateAsync(new IdentityRole() { Name = "Moderator" });

            return Ok("Roled created");
        }
    }
}

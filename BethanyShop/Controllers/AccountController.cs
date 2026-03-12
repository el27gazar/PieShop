using BethanyShop.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = registerVM.Email, Email = registerVM.Email };
                var result =await _userManager.CreateAsync(user, registerVM.Password);
               
                   await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index","Home");
                
                
            }
            return View(registerVM);
        }
        [HttpGet]
        public IActionResult Login() { 
            return View();
        
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM) {
            if (ModelState.IsValid)
            {
                IdentityUser user=await _userManager.FindByEmailAsync(loginVM.Email);
                if (await _userManager.CheckPasswordAsync(user,loginVM.Password))
                {
                    return RedirectToAction("Index", "Home");
                }
                //var result=await _signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password,false,false);
                //if (result.Succeeded)
                //{
                //    return RedirectToAction("Index", "Home");
                //}
                else
                {
                    ModelState.AddModelError("", "تحقق من حسايك");
                }
            }
            return View(loginVM);
        }

        public async Task<IActionResult> Logout()
        {
           await _signInManager.SignOutAsync();
            return RedirectToAction("index", "home");
        }
    }
}

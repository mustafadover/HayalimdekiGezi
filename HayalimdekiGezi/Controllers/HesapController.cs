using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HayalimdekiGezi.Controllers
{
    public class HesapController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        public IActionResult Index()
        {
            return View();
        }
    }
}

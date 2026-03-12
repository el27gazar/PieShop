using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

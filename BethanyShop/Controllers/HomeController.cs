using BethanyShop.Models;
using BethanyShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPieRepository _pieRepository;

        public HomeController(IPieRepository pieRepository)
        {
            _pieRepository = pieRepository;
        }

        public IActionResult Index()
        {
            var piesOfTheWeek = _pieRepository.PiesOfTheWeek;
            var piesOfTheWeekVM = new HomeVM(piesOfTheWeek);
            return View(piesOfTheWeekVM);
        }
    }
}

using BethanyShop.Models;
using BethanyShop.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    public class PieController : Controller
    {
        private readonly IPieRepository _pieRepository;
        private readonly ICategoryRepository _categoryRepository;
        public PieController(IPieRepository pieRepository, ICategoryRepository categoryRepository)
        {
            _pieRepository = pieRepository;
            _categoryRepository = categoryRepository;

        }

        public IActionResult List()
        {
            var pies = new PieListVM(_pieRepository.AllPies, " Pies ");
            return View(pies);
        }
        public IActionResult Details(int id)
        {
            var pie = _pieRepository.GetPieById(id);
            return View(pie);
        }
    }
}

using BethanyShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    public class CartController : Controller
    {
        private readonly IShoppingItem _shoppingItem;
        private readonly IPieRepository _pieRepository;

        

        public CartController(IShoppingItem shoppingItem, IPieRepository pieRepository)
        {
            _shoppingItem = shoppingItem;
            _pieRepository = pieRepository;
        }

        public IActionResult AddToCart(int id)
        {
            var selectedPie = _pieRepository.AllPies
                .FirstOrDefault(p => p.PieId == id);

            if (selectedPie != null)
            {
                _shoppingItem.AddToCart(selectedPie);
            }

            return RedirectToAction("GetCarts");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var selectedPie = _pieRepository.AllPies
                .FirstOrDefault(p => p.PieId == id);

            if (selectedPie != null)
            {
                _shoppingItem.RemoveFromCart(selectedPie);
            }

            return RedirectToAction("GetCarts");
        }

        public IActionResult ClearCart()
        {
            _shoppingItem.ClearCart();
            return RedirectToAction("GetCarts");
        }

        public IActionResult GetCarts()
        {
            var items = _shoppingItem.GetShoppingCartItems();
            var total = _shoppingItem.GetShoppingCartTotal();

            ViewBag.Total = total;

            return View(items);
        }

      



        public IActionResult Index()
        {
            return RedirectToAction("GetCarts");
        }
    }
}
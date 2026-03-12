using BethanyShop.Data;
using BethanyShop.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BethanyShop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IShoppingItem _shoppingItem;

        private readonly IOrder _order;


        public OrderController(IOrder order)
        {

            _order = order;

        }

        public IActionResult Index()
        {
            var orders = _order.GetAllOrders();
            return View(orders);
        }
        [HttpGet]
        public IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Checkout(Order order)
        {
            if (ModelState.IsValid)
            {
                _order.CreateOrder(order);
                return RedirectToAction("CheckoutComplete");
            }
            return View(order);
        }
        [HttpPost]
        public IActionResult CheckoutComplete()
        {
            ViewBag.CheckoutCompleteMessage = "Thanks for your order. You'll soon enjoy our delicious pies!";
            return View();
        }
    }
}

using BethanyShop.Data;
using BethanyShop.Models;

namespace BethanyShop.Implementation
{
    public class OrderRepository : IOrder
    {
        private readonly AppDbContext _appDbContext;
        private readonly IShoppingItem _shoppingCart;
        public OrderRepository(AppDbContext appDbContext, IShoppingItem shoppingCart)
        {
            _appDbContext = appDbContext;
            _shoppingCart = shoppingCart;
        }
        public void CreateOrder(Order order)
        {

            order.OrderPlaced = DateTime.Now;

            List<ShoppingCartItem>? shoppingCartItems = _shoppingCart.GetShoppingCartItems();
            order.OrderTotal = _shoppingCart.GetShoppingCartTotal();

            order.OrderDetails = new List<OrderDetail>();


            foreach (var shoppingCartItem in shoppingCartItems)
            {
                var orderDetail = new OrderDetail
                {
                    Amount = shoppingCartItem.Amount,
                    PieId = shoppingCartItem.Pie.PieId,
                    Price = shoppingCartItem.Pie.Price
                };

                order.OrderDetails.Add(orderDetail);
            }

            _appDbContext.Orders.Add(order);

           _appDbContext.SaveChanges();
        }

        public List<Order> GetAllOrders()
        {
          return _appDbContext.Orders.ToList();
        }
    }
}


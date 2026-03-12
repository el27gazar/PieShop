using BethanyShop.Data;
using BethanyShop.Models;
using Microsoft.EntityFrameworkCore;

namespace BethanyShop.Implementation
{
    public class ShoppingItemRepository : IShoppingItem
    {
        private readonly AppDbContext _context;

        



        public List<ShoppingCartItem> ShoppingCartItems { get; set; }

        public string? ShoppingCaId { get; set; }
        public ShoppingItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public static ShoppingItemRepository GetCart(IServiceProvider services)
        {
            ISession? session = services.GetRequiredService<IHttpContextAccessor>()?.HttpContext?.Session;

            AppDbContext context = services.GetService<AppDbContext>() ?? throw new Exception("Error initializing");

            string cartId = session?.GetString("CartId") ?? Guid.NewGuid().ToString();

            session?.SetString("CartId", cartId);

            return new ShoppingItemRepository(context) { ShoppingCaId = cartId };
        }

        public void AddToCart(Pie pie)
        {
          var shoppingCartItem = _context.Carts.SingleOrDefault(
                s => s.Pie.PieId == pie.PieId && s.ShoppingCartId == ShoppingCaId);
            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    Pie = pie,
                    Amount = 1,
                    ShoppingCartId = ShoppingCaId
                };
                _context.Carts.Add(shoppingCartItem);

            }
            else
            {
                shoppingCartItem.Amount++;
            }
            _context.SaveChanges();
        }

        public void RemoveFromCart(Pie pie)
        {
            var shoppingCartItem = _context.Carts.SingleOrDefault(
                s => s.Pie.PieId == pie.PieId && s.ShoppingCartId == ShoppingCaId);
            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Amount > 1)
                {
                    shoppingCartItem.Amount--;
                }
                else
                {
                    _context.Carts.Remove(shoppingCartItem);
                }
                _context.SaveChanges();
            }

        }

        public void ClearCart()
        {
           _context.Carts.RemoveRange(_context.Carts.Where(c => c.ShoppingCartId == ShoppingCaId));
            _context.SaveChanges();
        }

        public List<ShoppingCartItem> GetShoppingCartItems()
        {
            var items = _context.Carts.Where(c => c.ShoppingCartId == ShoppingCaId).Include(s => s.Pie).ToList();
            var total = items.Select(c => c.Pie.Price * c.Amount).Sum();
            return items;
        }

        public decimal GetShoppingCartTotal()
        {
            var total = _context.Carts.Where(c => c.ShoppingCartId == ShoppingCaId).Select(c => c.Pie.Price * c.Amount).Sum();
            return total;
        }


    }
}

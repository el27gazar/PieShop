namespace BethanyShop.Models
{
    public interface IShoppingItem
    {
        

        public void AddToCart(Pie pie);
        public void RemoveFromCart(Pie pie);

        public decimal GetShoppingCartTotal();// get the total price of all items in the shopping cart

        public void ClearCart();// clear all items in the shopping cart
        public List<ShoppingCartItem> GetShoppingCartItems();// get all items in the shopping cart
        public List<ShoppingCartItem> ShoppingCartItems { get; set; }//cart self

    }
}

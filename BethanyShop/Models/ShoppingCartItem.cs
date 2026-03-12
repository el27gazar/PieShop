namespace BethanyShop.Models
{
    public class ShoppingCartItem
    {

        public int ShoppingCartItemId { get; set; }// id item in the shopping cart

        public Pie Pie { get; set; }

        public int Amount { get; set; }


        public string ShoppingCartId { get; set; }//  id  for cart itself , not for item in the cart, but for the cart as a whole, so that we can identify which items belong to which cart.



    }
}

namespace BethanyShop.Models
{
    public interface IOrder
    {
        public void CreateOrder(Order order);

       public List<Order> GetAllOrders();


    }
}

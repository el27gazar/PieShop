using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BethanyShop.Models
{
    public class OrderDetail
    {

        [BindNever]
        public int OrderDetailId { get; set; }//دي اي دي بتاع ال اوردر
          public int OrderId { get; set; }//دي لكل اوردر جوه 
            public int PieId { get; set; }
            public int Amount { get; set; }
            public decimal Price { get; set; }
            public Pie Pie { get; set; } = default!;
            public Order Order { get; set; } = default!;
        
    }
}

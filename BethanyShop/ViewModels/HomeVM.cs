using BethanyShop.Models;

namespace BethanyShop.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Pie> PiesOfTheWeek { get; set; }

        public HomeVM(IEnumerable<Pie> piesOfTheWeek)
        {
            PiesOfTheWeek = piesOfTheWeek;
        }
    }
}

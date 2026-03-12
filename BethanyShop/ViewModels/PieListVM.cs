using BethanyShop.Models;

namespace BethanyShop.ViewModels
{
    public class PieListVM
    {
        public IEnumerable<Pie> Pies { get; set; } = default!;
        public string? CurrentCategory { get; set; }

        public PieListVM(IEnumerable<Pie> pies, string current)
        {
            Pies = pies;
            CurrentCategory = current;
        }
    }
}

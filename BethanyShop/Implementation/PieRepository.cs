using BethanyShop.Data;
using BethanyShop.Models;
using Microsoft.EntityFrameworkCore;

namespace BethanyShop.Implementation
{
    public class PieRepository : IPieRepository
    {
        private readonly AppDbContext _appDbContext;

        public PieRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        IEnumerable<Pie> IPieRepository.AllPies
        {           
            get
            {
                return _appDbContext.Pies.Include(p=>p.Category);
            }
        }

        IEnumerable<Pie> IPieRepository.PiesOfTheWeek {
                       
            get
            {
                return _appDbContext.Pies.Include(p => p.Category).Where(p => p.IsPieOfTheWeek);
            }
        }

        Pie? IPieRepository.GetPieById(int pieId)
        {
            var pie =_appDbContext.Pies.FirstOrDefault(p => p.PieId == pieId);
            return pie;
        }
    }
}

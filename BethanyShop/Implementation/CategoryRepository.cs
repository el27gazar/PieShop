using BethanyShop.Data;
using BethanyShop.Models;

namespace BethanyShop.Implementation
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly AppDbContext _appDbContext;
        public CategoryRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        IEnumerable<Category> ICategoryRepository.AllCategories
        {
            get
            {
                return _appDbContext.Categories;
            }
        }

    }
}

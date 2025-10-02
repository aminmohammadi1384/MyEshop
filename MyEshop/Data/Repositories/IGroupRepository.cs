using MyEshop.Models;

namespace MyEshop.Data.Repositories
{
    public interface IGroupRepository
    {
        IEnumerable<Category> GetAllCategories();
        IEnumerable<ShowGroupViewModel> GetGroupForShow();
    }

    public class GroupRepository : IGroupRepository
    {
        private MyEshopContext _context;
        public GroupRepository(MyEshopContext context)
        {
            this._context = context;
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _context.categories;
        }

        

        public IEnumerable<ShowGroupViewModel> GetGroupForShow()
        {
            return _context.categories
                .Select(c => new ShowGroupViewModel()
                {
                    GroupId = c.Id,
                    Name = c.Name,
                    ProductCount = _context.CategoryToProduct.Count(g => g.CategoryId == c.Id)
                }).ToList();
        }
    }
}

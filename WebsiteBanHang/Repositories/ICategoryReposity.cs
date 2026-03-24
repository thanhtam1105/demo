using WebsiteBanHang.Models;

namespace WebsiteBanHang.Repositories
{
    public interface ICategoryReposity
    {
        IEnumerable<Category> GetAllCategories();
    }
}

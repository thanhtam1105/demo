using WebsiteBanHang.Models;
using System.Linq;
using System.Collections.Generic;
namespace WebsiteBanHang.Repositories
{
    public class MockCategoryReposity : ICategoryReposity
    {
            private List<Category> _categoryList;
            public MockCategoryReposity()
            {
                _categoryList = new List<Category>
                   {
                        new Category { Id = 1, Name = "Laptop" },
                        new Category { Id = 2, Name = "Desktop" },
                        new Category { Id = 3, Name = "Mouse" },
                        new Category { Id = 4, Name = "Keyboard" }
                    };
            }
            public IEnumerable<Category> GetAllCategories()
            {
                return _categoryList;
            }
    }
}

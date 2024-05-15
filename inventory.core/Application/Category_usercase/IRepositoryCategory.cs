using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.Category_usercase
{
    public interface IRepositoryCategory
    {
        bool AddCategory(Category category);
        bool DeleteCategory(Category category);
        bool UpdateCategory(Category category);
        Category? GetCategory(Guid ID);
        List<Category> GetCategories();
    }
}

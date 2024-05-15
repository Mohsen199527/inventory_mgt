using inventory.core.Models;

namespace inventory.core.Application.Category_usercase
{
    public interface ICategoryServices
    {
        bool AddCategory(Category category);
        bool DeleteCategory(Category category);
        bool UpdateCategory(Category category);
        Category? GetCategory(Guid ID);
        List<Category> GetCategories();
    }
}

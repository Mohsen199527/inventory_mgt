using inventory.core.Models;

namespace inventory.core.Application.Category_usercase
{
    public class CategoryServices : ICategoryServices
    {
        private readonly IRepositoryCategory _repositoryCategory;

        public CategoryServices(IRepositoryCategory repositoryCategory)
        {
            _repositoryCategory = repositoryCategory;
        }
        public bool AddCategory(Category category)
        {
           return _repositoryCategory.AddCategory(category);
        }

        public bool DeleteCategory(Category category)
        {
           return _repositoryCategory.DeleteCategory(category);
        }

        public List<Category> GetCategories()
        {
           return _repositoryCategory.GetCategories();
        }

        public Category? GetCategory(Guid ID)
        {
            return _repositoryCategory.GetCategory(ID);
        }

        public bool UpdateCategory(Category category)
        {
           return _repositoryCategory.UpdateCategory(category);
        }
    }
}

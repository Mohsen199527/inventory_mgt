using inventory.core.Application.Category_usercase;
using inventory.core.Models;

namespace inventory.services
{
    public class CategoryService : IRepositoryCategory
    {
        public bool AddCategory(Category category)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Categories.Add(category);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteCategory(Category category)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Categories.Remove(category);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Category> GetCategories()
        {
            return new AppDBContext().Categories.ToList();
        }

        public Category? GetCategory(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Categories.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Category();
            }
        }

        public bool UpdateCategory(Category category)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _str = _db.Categories.SingleOrDefault(_ => _.ID == category.ID);
                    _str!.Name = category.Name;
                    _str.Status = category.Status;
                    _str.ParentCategory = category.ParentCategory;
                    _str.CategoryID = category.CategoryID;
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

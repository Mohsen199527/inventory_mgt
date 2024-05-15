using inventory.core.Application.size_usercase;
using inventory.core.Models;

namespace inventory.services
{
    public class SizeService : IRepositorySize
    {
        public bool AddSize(ItemSize itemSize)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.ItemSizes.Add(itemSize);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteSize(ItemSize itemSize)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.ItemSizes.Remove(itemSize);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public ItemSize? GetSize(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.ItemSizes.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new ItemSize();
            }
        }

        public List<ItemSize> GetSizes()
        {
            return new AppDBContext().ItemSizes.ToList();
        }

        public bool UpdateSize(ItemSize itemSize)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _itmc = _db.ItemSizes.SingleOrDefault(_ => _.ID == itemSize.ID);
                    _itmc!.Name = itemSize.Name;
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

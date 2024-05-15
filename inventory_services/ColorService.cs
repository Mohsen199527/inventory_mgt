using inventory.core.Application.color_usercase;
using inventory.core.Models;

namespace inventory.services
{
    public class ColorService : IRepositoryColor
    {
        public bool AddColor(ItemColor itemColor)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.ItemColors.Add(itemColor);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteColor(ItemColor itemColor)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.ItemColors.Remove(itemColor);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public ItemColor? GetColor(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.ItemColors.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new ItemColor();
            }
        }

        public List<ItemColor> GetColors()
        {
            return new AppDBContext().ItemColors.ToList();
        }

        public bool UpdateColor(ItemColor itemColor)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _itmc = _db.ItemColors.SingleOrDefault(_ => _.ID == itemColor.ID);
                    _itmc!.Name = itemColor.Name;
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

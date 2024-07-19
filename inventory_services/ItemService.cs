using inventory.core.Application.item_usercase;
using inventory.core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class ItemService : IRepositoryItem 
    {
        
        public bool AddItem(Item item)
        {
            try
            {
                using (AppDBContext _db = new AppDBContext())
                {
                    _db.Items.Add(item);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteItem(Item item)
        {
            try
            {
                using (AppDBContext _db = new AppDBContext())
                {
                    _db.Items.Remove(item);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Item? GetItem(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Items?
                        .Include(i => i.Units)!.ThenInclude(p=> p.Prices)!.ThenInclude(p=> p.PriceName)
                        .Include(i => i.Color)
                        .Include(i => i.Size)
                        .Include(i => i.Company)
                        .Include(i => i.Origin)
                        .Include(i => i.Store)
                        .Include(i => i.Category)
                        .SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Item();
            }
        }

        public List<Item> GetItems()
        {
            return new AppDBContext().Items
            .Include(i => i.Units)!.ThenInclude(p => p.Prices)!.ThenInclude(p => p.PriceName)
            .Include(i => i.Color)
            .Include(i => i.Size)
            .Include(i => i.Company)
            .Include(i => i.Origin)
            .Include(i => i.Store)
            .Include(i => i.Category)
            .ToList();
        }

        public List<ItemUnit> GetItemUnits(Guid ID)
        {
            return new AppDBContext().ItemUnits.Where(n => n.ItemID == ID).ToList();
        }

        public bool UpdateItem(Item item)
        {
            try
            {
                using (AppDBContext _db = new AppDBContext())
                {
                    if (_db.Items.Any(n => n.ID == item.ID))
                    {
                        Item _itm = _db.Items.Include(n => n.Units)!.ThenInclude(n => n.Prices).FirstOrDefault(n => n.ID == item.ID)!;
                        _itm.Units = item.Units;
                        _itm.SKU = item.SKU;
                        _itm.Status = item.Status;
                        _itm.Shortcut = item.Shortcut;
                        _itm.ColorID = item.ColorID;
                        _itm.CompanyID = item.CompanyID;
                        _itm.Name = item.Name;
                        _itm.Barcode = item.Barcode;
                        _itm.SizeID = item.SizeID;
                        _itm.OriginID = item.OriginID;
                        _itm.DefaultStore = item.DefaultStore;
                        _db.SaveChanges();
                    }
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

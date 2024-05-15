using inventory.core.Application.store_usercase;
using inventory.core.Models;

namespace inventory.services
{
    public class StoreService : IRepositoryStore
    {

        public bool AddStore(Store store)
        {
            try
            {
            using (var _db = new AppDBContext())
            {
                    _db.Stores.Add(store);
                    _db.SaveChanges();
            }
            return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteStore(Store store)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Stores.Remove(store);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Store? GetStore(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Stores.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Store();
            }
        }

        public List<Store> GetStores()
        {
            using (var _db = new AppDBContext())
            {
                return _db.Stores.ToList();
            }
        }

        public bool UpdateStore(Store store)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _str = _db.Stores.SingleOrDefault(_ => _.ID == store.ID);
                    _str!.PhoneNumber = store.PhoneNumber;
                    _str.Name = store.Name;
                    _str.IsUsed = store.IsUsed;
                    _str.Email = store.Email;
                    _str.HasTelegram = store.HasTelegram;
                    _str.HasViber = store.HasViber;
                    _str.HasWhatsapp = store.HasWhatsapp;
                    _str.Address = store.Address;
                    _str.Status = store.Status;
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

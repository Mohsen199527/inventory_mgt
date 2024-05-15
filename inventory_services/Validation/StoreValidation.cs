using inventory.core.Models;
namespace inventory.services.Validation
{
    public class StoreValidation
    {
        public static bool IsDuplicateStoreName(Store store)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                   return _db.Stores.Any(n=> n.Name == store.Name && (store.ID == Guid.Empty || n.ID != store.ID));
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static bool IsDuplicatePhoneNumber(Store store)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    if (!string.IsNullOrWhiteSpace(store.PhoneNumber))
                    {
                        return _db.Stores.Any(n => n.PhoneNumber == store.PhoneNumber && (store.ID == Guid.Empty || n.ID != store.ID));
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

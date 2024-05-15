using inventory_mgt.ViewModels;
using inventory.services.Validation;
using inventory.core.Models;
namespace inventory_mgt.Extensions
{
    public static class AddStoreExtension
    {
        public static AddStoreViewModel IsDuplicatePhoneNumber(this AddStoreViewModel vm , Store store)
        {
           if (StoreValidation.IsDuplicatePhoneNumber(store))
            {
                throw new Exception("رقم الهاتف موجود لذا مخزن اخر");
            }
            return vm;
        }

        public static AddStoreViewModel IsDuplicateStoreName(this AddStoreViewModel vm, Store store)
        {
            if (StoreValidation.IsDuplicateStoreName(store))
            {
                throw new Exception("اسم المخزن موجود لذا مخزن اخر");
            }
            return vm;
        }
    }
}

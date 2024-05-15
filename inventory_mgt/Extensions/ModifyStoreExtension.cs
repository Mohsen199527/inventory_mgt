using inventory.services.Validation;
using inventory_mgt.ViewModels;

using inventory.core.Models;
namespace inventory_mgt.Extensions
{
    public static class ModifyStoreExtension
    {
        public static ModifyStoreViewModel IsDuplicatePhoneNumber(this ModifyStoreViewModel vm ,Store store )
        {
            if (StoreValidation.IsDuplicatePhoneNumber(store))
            {
                throw new Exception("رقم الهاتف موجود لذا مخزن اخر");
            }
            return vm;
        }

        public static ModifyStoreViewModel IsDuplicateStoreName(this ModifyStoreViewModel vm, Store store)
        {
            if (StoreValidation.IsDuplicateStoreName(store))
            {
                throw new Exception("اسم المخزن موجود لذا مخزن اخر");
            }
            return vm;
        }
    }
}

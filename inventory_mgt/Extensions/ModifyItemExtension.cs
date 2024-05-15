using inventory.core.Models;
using inventory.services.Validation;
using inventory_mgt.ViewModels;
namespace inventory_mgt.Extensions
{
    public static class ModifyItemExtension
    {
        public static ModifyItemViewModel IsNullItemName(this ModifyItemViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.ItemName)) { throw new Exception("حقل الاسم فارغ"); }
            return vm;
        }

        public static ModifyItemViewModel IsNullSKU(this ModifyItemViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.SKU)) { throw new Exception("حقل رمز الصنف فارغ"); }
            return vm;
        }

        public static ModifyItemViewModel IsNullDefualtStore(this ModifyItemViewModel vm)
        {
            if (vm.DefaultStore is null) { throw new Exception("حقل المخزن فارغ"); }
            return vm;
        }

        public static ModifyItemViewModel IsNullCategory(this ModifyItemViewModel vm)
        {
            if (vm.Category is null) { throw new Exception("حقل المجموعة فارغ"); }
            return vm;
        }

        public static ModifyItemViewModel IsNullItemUnit(this ModifyItemViewModel vm)
        {
            if (vm.ItemUnits is null || vm.ItemUnits.Count <= 0) { throw new Exception("يجب يحتوي الصنف على وحدة واحدة على الاقل"); }
            return vm;
        }

        public static ModifyItemViewModel IsDuplicateItem(this ModifyItemViewModel vm, Item item)
        {
            if (ItemValidation.IsDuplicateItem(item)) 
            {
                if (item.HasVariant)
                {
                    throw new Exception("بيانات الصنف موجودة مسبقا"); 
                }
                else
                {
                    throw new Exception("تأكد من عدم تكرار الاسم او الرمز لصنف");
                }

            }
            return vm;
        }

        public static ModifyItemViewModel IsDuplicateItemUnit(this ModifyItemViewModel vm, Item item)
        {
            if (ItemValidation.IsDuplicateItemUnit(item)) { throw new Exception("باركود الوحدة لصنف موجود مسبقا"); }
            return vm;
        }

        public static ModifyItemViewModel CheckValidateOfVariant(this ModifyItemViewModel vm)
        {
            if (vm.ItemSize is null && vm.ItemColor is null && vm.HasVariant) { throw new Exception("في نمط تعدد يجب على الاقل ان يكون لصنف اما لون او حجم"); }
            return vm;
        }
    }
}

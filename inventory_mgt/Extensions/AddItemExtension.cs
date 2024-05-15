using inventory.core.Models;
using inventory_mgt.ViewModels;
using inventory.services.Validation;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Map.Native;
using DevExpress.Mvvm.Native;

namespace inventory_mgt.Extensions
{
    public static class AddItemExtension
    {
        public static AddItemViewModel IsNullItemName(this AddItemViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.ItemName)) { throw new Exception("حقل الاسم فارغ"); }
            return vm;
        }

        public static AddItemViewModel IsNullSKU(this AddItemViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.SKU)) { throw new Exception("حقل رمز الصنف فارغ"); }
            return vm;
        }

        public static AddItemViewModel IsNullDefualtStore(this AddItemViewModel vm)
        {
            if (vm.DefaultStore is null) { throw new Exception("حقل المخزن فارغ"); }
            return vm;
        }

        public static AddItemViewModel IsNullCategory (this AddItemViewModel vm)
        {
            if (vm.Category is null) { throw new Exception("حقل المجموعة فارغ"); }
            return vm;
        }

        public static AddItemViewModel IsNullItemUnit(this AddItemViewModel vm)
        {
            if (vm.ItemUnits is null || vm.ItemUnits.Count <= 0) { throw new Exception("يجب يحتوي الصنف على وحدة واحدة على الاقل"); }
            return vm;
        }

        public static AddItemViewModel IsDuplicateItem(this AddItemViewModel vm , Item item)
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

        public static AddItemViewModel IsDuplicateItemUnit(this AddItemViewModel vm, Item item)
        {
            if (ItemValidation.IsDuplicateItemUnit(item)) { throw new Exception("باركود الوحدة لصنف موجود مسبقا"); }
            return vm;
        }

        public static AddItemViewModel CheckValidateOfVariant(this AddItemViewModel vm)
        {
            if (vm.ItemSize is null && vm.ItemColor is null && vm.HasVariant) { throw new Exception("في نمط تعدد يجب على الاقل ان يكون لصنف اما لون او حجم"); }
            return vm;
        }

        public static AddItemViewModel CheckExistingOfUnit(this AddItemViewModel vm, Guid ID)
        {
            if (vm.ItemUnits.Any(n=> n.UnitID == ID)) { throw new Exception("الوحدة موجودة مسبقا"); }
            return vm;
        }

        public static bool CheckExistingOfPrice(this AddItemViewModel vm, ItemUnit itemUnit , Guid PriceID)
        {
            return itemUnit.Prices.Any(n => n.PriceNameID == PriceID);
        }

        public static AddItemViewModel SetDefaultForSelectPrice(this AddItemViewModel vm , ItemUnit itemUnit, Guid PriceID)
        {
            itemUnit.Prices?
                .Where(n => n.PriceNameID == PriceID)
                .ForEach(n => n.Default = true);
            return vm;
        }

        public static AddItemViewModel RemoveDefaultForUnSelectPrices(this AddItemViewModel vm , ItemUnit itemUnit, Guid PriceID)
        {
            itemUnit.Prices?
                .Where(n => n.PriceNameID != PriceID)
                .ForEach(n => n.Default = false);
            return vm;
        }

    }
}

using inventory.services.Validation;
using inventory_mgt.ViewModels;
using inventory.core.Models;
namespace inventory_mgt.Extensions
{
    public static class ModifyUnitExtension
    {
        public static ModifyUnitViewModel IsDuplicateUnitName(this ModifyUnitViewModel vm, Unit unit)
        {
            if (UnitValidation.IsDuplicateUnitName(unit))
            {
                throw new Exception("اسم الوحدة موجود مسبقا");
            }
            return vm;
        }
    }
}

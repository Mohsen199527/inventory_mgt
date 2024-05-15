using inventory.core.Models;
using inventory.services.Validation;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Extensions
{
    public static class AddUnitExtension
    {
        public static AddUnitViewModel IsDuplicateUnitName(this AddUnitViewModel vm, Unit unit)
        {
            if (UnitValidation.IsDuplicateUnitName(unit))
            {
                throw new Exception("اسم الوحدة موجود مسبقا");
            }
            return vm;
        }
    }
}

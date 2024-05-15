using inventory.core.Models;

namespace inventory.services.Validation
{
    public class UnitValidation
    {
        public static bool IsDuplicateUnitName(Unit unit)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Units.Any(n => n.Name == unit.Name && (unit.ID == Guid.Empty || n.ID != unit.ID));
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

using inventory.core.Models;

namespace inventory.core.Application.unit_usercase
{
    public interface IRepositoryUnit
    {
        void AddUnit(Unit unit);
        void UpdateUnit(Unit unit);
        void DeleteUnit(Unit unit);
        Unit? GetUnit(Guid ID);
        List<Unit> GetUnits();
    }
}

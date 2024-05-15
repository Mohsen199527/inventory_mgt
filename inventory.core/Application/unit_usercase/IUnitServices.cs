using inventory.core.Models;
using System.Security.Cryptography;

namespace inventory.core.Application.unit_usercase
{
    public interface IUnitServices
    {
        void AddUnit(Unit unit);
        void UpdateUnit(Unit unit);
        void DeleteUnit(Unit unit);
        Unit? GetUnit(Guid ID);
        List<Unit> GetUnits();
    }
}

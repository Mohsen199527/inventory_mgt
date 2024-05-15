using inventory.core.Models;
namespace inventory.core.Application.unit_usercase
{
    public class UnitServices : IUnitServices
    {
        private readonly IRepositoryUnit _repositoryUnit;

        public UnitServices(IRepositoryUnit repositoryUnit)
        {
            _repositoryUnit = repositoryUnit;
        }
        public void AddUnit(Unit unit)
        {
            _repositoryUnit.AddUnit(unit);
        }

        public void DeleteUnit(Unit unit)
        {
            _repositoryUnit.DeleteUnit(unit); 
        }

        public Unit? GetUnit(Guid ID)
        {
           return _repositoryUnit.GetUnit(ID);
        }

        public List<Unit> GetUnits()
        {
            return _repositoryUnit.GetUnits();
        }

        public void UpdateUnit(Unit unit)
        {
            _repositoryUnit.UpdateUnit(unit);
        }
    }
}

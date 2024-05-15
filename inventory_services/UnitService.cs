using inventory.core.Application.unit_usercase;
using inventory.core.Models;

namespace inventory.services
{
    public class UnitService : IRepositoryUnit
    {
        public void AddUnit(Unit unit)
        {
            using (var _db = new AppDBContext())
            {
                _db.Units.Add(unit);
                _db.SaveChanges();
            }
        }

        public void DeleteUnit(Unit unit)
        {
            using (var _db = new AppDBContext())
            {
                _db.Units.Remove(unit);
                _db.SaveChanges();
            }
        }

        public Unit? GetUnit(Guid ID)
        {
            using (var _db = new AppDBContext())
            {
                if (_db.Units.Any(n => n.ID == ID))
                {
                    return _db.Units.SingleOrDefault(n => n.ID == ID);
                }
                else
                {
                   return new Unit();
                }
            }
        }

        public List<Unit> GetUnits()
        {
            using (var _db = new AppDBContext())
            {
                  return _db.Units.ToList();
            }
        }

        public void UpdateUnit(Unit unit)
        {
            using (var _db = new AppDBContext())
            {
                var _unit = _db.Units.SingleOrDefault(n=> n.ID == unit.ID);
                _unit!.Name = unit.Name;
                _unit.Status = unit.Status;
                _unit.Visability = unit.Visability;
                _db.SaveChanges();
            }
        }
    }
}

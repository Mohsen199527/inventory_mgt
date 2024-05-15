using inventory.core.Application.origin_usercase;
using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class OriginService : IRepositoryOrigin
    {
        public bool AddOrigin(Origin origin)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Origins.Add(origin);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteOrigin(Origin origin)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Origins.Remove(origin);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Origin? GetOrigin(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Origins.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Origin();
            }
        }

        public List<Origin> GetOrigins()
        {
            return new AppDBContext().Origins.ToList();
        }

        public bool UpdateOrigin(Origin origin)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _itmc = _db.Origins.SingleOrDefault(_ => _.ID == origin.ID);
                    _itmc!.Name = origin.Name;
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

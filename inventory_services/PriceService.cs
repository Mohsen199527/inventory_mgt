using inventory.core.Application.price_usercase;
using inventory.core.Application.purchase_usercase;
using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class PriceService : IRepositoryPrice
    {
        public bool UpdatePrice(Price price)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Update(price);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public bool UpdatePrice(IEnumerable<Price> prices)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.UpdateRange(prices);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
    }
}

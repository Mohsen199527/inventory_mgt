using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.price_usercase
{
    public interface IRepositoryPrice
    {
        bool UpdatePrice(Price price);
        bool UpdatePrice(IEnumerable<Price> prices);
    }
}

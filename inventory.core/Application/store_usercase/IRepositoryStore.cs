using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.store_usercase
{
    public interface IRepositoryStore
    {
        List<Store> GetStores();
        Store? GetStore(Guid ID);
        bool AddStore(Store store);
        bool UpdateStore(Store store);
        bool DeleteStore(Store store);
    }
}

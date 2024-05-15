using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.store_usercase
{
    public class StoreServicses : IStoreServices
    {
        private readonly IRepositoryStore _repositoryStore;

        public StoreServicses(IRepositoryStore repositoryStore)
        {
            this._repositoryStore = repositoryStore;
        }
        public bool AddStore(Store store)
        {
            return this._repositoryStore.AddStore(store);
        }

        public bool DeleteStore(Store store)
        {
            return this._repositoryStore.DeleteStore(store);
        }

        public Store? GetStore(Guid ID)
        {
            return this._repositoryStore.GetStore(ID);
        }

        public List<Store> GetStores()
        {
            return this._repositoryStore.GetStores();
        }

        public bool UpdateStore(Store store)
        {
            return this._repositoryStore.UpdateStore(store);
        }
    }
}

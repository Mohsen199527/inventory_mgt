using System.ComponentModel.DataAnnotations;
using inventory.core.Models;
namespace inventory.core.Application.store_usercase
{
    public interface IStoreServices
    {
        List<Store> GetStores();
        Store? GetStore(Guid ID);
        bool AddStore(Store store);
        bool UpdateStore(Store store);
        bool DeleteStore(Store store);
    }
}

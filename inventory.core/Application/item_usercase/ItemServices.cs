using inventory.core.Models;

namespace inventory.core.Application.item_usercase
{
    public class ItemServices : IItemServices
    {
        public IRepositoryItem _repositoryItem { get; }
        public ItemServices(IRepositoryItem repositoryItem)
        {
            _repositoryItem = repositoryItem;
        }

        public bool AddItem(Item item)
        {
            return _repositoryItem.AddItem(item);
        }

        public bool DeleteItem(Item item)
        {
            return _repositoryItem.DeleteItem(item);
        }

        public Item? GetItem(Guid ID)
        {
            return _repositoryItem.GetItem(ID);
        }

        public List<Item> GetItems()
        {
            return _repositoryItem.GetItems();
        }

        public bool UpdateItem(Item item)
        {
            return _repositoryItem.UpdateItem(item);
        }

        public List<ItemUnit> GetItemUnits(Guid ID)
        {
            return _repositoryItem.GetItemUnits(ID);
        }
    }
}

using inventory.core.Models;

namespace inventory.core.Application.item_usercase
{
    public interface IItemServices
    {
        bool AddItem(Item item);
        bool DeleteItem(Item item);
        bool UpdateItem(Item item);
        Item? GetItem(Guid ID);
        List<Item> GetItems();
        List<ItemUnit> GetItemUnits(Guid ID);

    }
}

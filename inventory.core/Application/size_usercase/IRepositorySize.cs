using inventory.core.Models;

namespace inventory.core.Application.size_usercase
{
    public interface IRepositorySize
    {
        bool AddSize(ItemSize itemSize);
        bool DeleteSize(ItemSize itemSize);
        bool UpdateSize(ItemSize itemSize);
        ItemSize? GetSize(Guid ID);
        List<ItemSize> GetSizes();
    }
}

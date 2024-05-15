using inventory.core.Models;

namespace inventory.core.Application.color_usercase
{
    public interface IColorServices
    {
        bool AddColor(ItemColor itemColor);
        bool DeleteColor(ItemColor itemColor);
        bool UpdateColor(ItemColor itemColor);
        ItemColor? GetColor(Guid ID);
        List<ItemColor> GetColors();
    }
}

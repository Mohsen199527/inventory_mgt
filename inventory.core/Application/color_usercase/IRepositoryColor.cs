using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.color_usercase
{
    public interface IRepositoryColor
    {
        bool AddColor(ItemColor itemColor);
        bool DeleteColor(ItemColor itemColor);
        bool UpdateColor(ItemColor itemColor);
        ItemColor? GetColor(Guid ID);
        List<ItemColor> GetColors();
    }
}

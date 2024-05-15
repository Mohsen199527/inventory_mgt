using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.color_usercase
{
    public class ColorServices : IColorServices
    {
        private readonly IRepositoryColor _repositoryColors;

        public ColorServices(IRepositoryColor repositoryColors)
        {
            _repositoryColors = repositoryColors;
        }

        public bool AddColor(ItemColor itemColor)
        {
           return _repositoryColors.AddColor(itemColor);
        }

        public bool DeleteColor(ItemColor itemColor)
        {
            return _repositoryColors.DeleteColor(itemColor);
        }

        public ItemColor? GetColor(Guid ID)
        {
            return _repositoryColors.GetColor(ID);
        }

        public List<ItemColor> GetColors()
        {
            return _repositoryColors.GetColors();
        }

        public bool UpdateColor(ItemColor itemColor)
        {
            return _repositoryColors.UpdateColor(itemColor);
        }
    }
}

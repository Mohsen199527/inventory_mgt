using inventory.core.Application.color_usercase;
using inventory.core.Models;
using inventory.services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class ColorsViewModel:INotifyPropertyChanged
    {
        private readonly ColorServices services = new ColorServices(new ColorService());
        private List<ItemColor> _colors = new List<ItemColor>();
        public List<ItemColor> Colors
        {
            get
            {
                return _colors;
            }
            set
            {
                _colors = value;
                OnProp();
            }
        }

        public ColorsViewModel()
        {
            LoadColors();
        }

        public void LoadColors()
        {
            Colors = services.GetColors();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

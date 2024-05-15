using inventory.core.Application.company_usercase;
using inventory.core.Application.size_usercase;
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
    internal class SizesViewModel : INotifyPropertyChanged
    {
        private readonly SizeServices services = new SizeServices(new SizeService());
        private List<ItemSize> itemSizes = new List<ItemSize>();
        public List<ItemSize> ItemSizes
        {
            get
            {
                return itemSizes;
            }
            set
            {
                itemSizes = value;
                OnProp();
            }
        }

        public SizesViewModel()
        {
            LoadSizes();
        }

        public void LoadSizes()
        {
            ItemSizes = services.GetSizes();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

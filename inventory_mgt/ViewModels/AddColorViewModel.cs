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
    public class AddColorViewModel:INotifyPropertyChanged
    {
        private readonly ColorServices services = new ColorServices(new ColorService());

        private Guid _id;
        public Guid ID
        {
            get
            {
                return _id;
            }
            set
            {
                if (value != _id)
                {
                    _id = value;
                    OnProp(nameof(ID));
                }
            }
        }

        private string? _name;
        public string? Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (value != _name)
                {
                    _name = value;
                    OnProp(nameof(Name));
                }
            }
        }

        public void Save()
        {
            ItemColor itmC = new ItemColor()
            {
                Name = this.Name
            };
            services.AddColor(itmC);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

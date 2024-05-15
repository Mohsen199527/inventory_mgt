using inventory.core.Application.color_usercase;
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
    public class ModifySizeViewModel : INotifyPropertyChanged
    {
        private readonly SizeServices services = new SizeServices(new SizeService());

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

        public ModifySizeViewModel()
        {
            Load();
        }
        public void Update()
        {
            ItemSize itmS = new ItemSize()
            {
                ID = this.ID,
                Name = this.Name
            };
            services.UpdateSize(itmS);
        }

        public void Load()
        {
            FillColorInFields(services.GetSize(Shared.SelectedRowID) ?? new ItemSize());
        }

        public void FillColorInFields(ItemSize itemSize)
        {
            this.ID = itemSize.ID;
            this.Name = itemSize.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}

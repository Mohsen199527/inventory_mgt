using inventory.core.Application.color_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class ModifyColorViewModel : INotifyPropertyChanged 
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

        public ModifyColorViewModel()
        {
            Load();
        }
        public void Update()
        {
            ItemColor itmC = new ItemColor()
            {
                ID = this.ID,
                Name = this.Name
            };
            services.UpdateColor(itmC);
        }

        public void Load()
        {
            FillColorInFields(services.GetColor(Shared.SelectedRowID) ?? new ItemColor());
        }

        public void FillColorInFields(ItemColor itemColor)
        {
            this.ID = itemColor.ID;
            this.Name = itemColor.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

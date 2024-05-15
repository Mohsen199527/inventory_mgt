using inventory.core.Application.origin_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class ModifyOriginViewModel : INotifyPropertyChanged
    {
        private readonly OriginServices services = new OriginServices(new OriginService());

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

        public ModifyOriginViewModel()
        {
            Load();
        }
        public void Update()
        {
            Origin org = new Origin()
            {
                ID = this.ID,
                Name = this.Name
            };
            services.UpdateOrigin(org);
        }

        public void Load()
        {
            FillOriginInFields(services.GetOrigin(Shared.SelectedRowID) ?? new Origin());
        }

        public void FillOriginInFields(Origin origin)
        {
            this.ID = origin.ID;
            this.Name = origin.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}


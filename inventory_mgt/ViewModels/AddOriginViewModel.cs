using inventory.core.Application.origin_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class AddOriginViewModel : INotifyPropertyChanged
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

        public void Save()
        {
            Origin org = new Origin()
            {
                Name = this.Name
            };
            services.AddOrigin(org);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

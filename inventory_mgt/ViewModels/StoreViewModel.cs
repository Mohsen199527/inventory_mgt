using inventory.core.Application.store_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace inventory_mgt.ViewModels
{
    public class StoreViewModel : INotifyPropertyChanged
    {
        private readonly StoreServicses servicses = new StoreServicses(new StoreService());
        private List<Store> _Stores = new List<Store>();
        public List<Store> Stores
        {   get 
            { 
                return _Stores; 
            }
            set 
            { 
                _Stores = value;
                OnProp(); 
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public StoreViewModel()
        {
            LoadStores();
        }

        public void LoadStores()
        {
            Stores = servicses.GetStores();
        }
    }
}

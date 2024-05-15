using inventory.core.Application.unit_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class UnitViewModel : INotifyPropertyChanged
    {
        private readonly UnitServices servicses = new UnitServices(new UnitService());
        private List<Unit> _Units = new List<Unit>();
        public List<Unit> Units
        {
            get
            {
                return _Units;
            }
            set
            {
                _Units = value;
                OnProp();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public UnitViewModel()
        {
            LoadUnits();
        }
        public void LoadUnits()
        {
            Units = servicses.GetUnits();
        }
    }
}

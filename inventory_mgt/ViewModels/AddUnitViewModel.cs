using inventory.core.Application.unit_usercase;
using inventory.core.Models;
using inventory.services;
using inventory_mgt.Extensions;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class AddUnitViewModel : INotifyPropertyChanged
    {
        private readonly UnitServices servicses = new UnitServices(new UnitService());

        private string _UnitName = string.Empty;
        public string UnitName
        {
            get
            {
                return _UnitName;
            }
            set
            {
                if (_UnitName != value)
                {
                    _UnitName = value;
                    OnProp();
                }
            }
        }

        private bool _IsVisability = false;
        public bool IsVisability
        {
            get
            {
                return _IsVisability;
            }
            set
            {
                if (_IsVisability != value)
                {
                    _IsVisability = value;
                    OnProp();
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void AddUnit()
        {
            Unit _unit = new Unit()
            {
                Name = UnitName,
                Status = IsVisability
            };
            this.IsDuplicateUnitName(_unit).
            servicses.AddUnit(_unit);
        }

    }
}

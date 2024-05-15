using inventory.core.Application.unit_usercase;
using inventory.core.Models;
using inventory.services;
using inventory_mgt.Extensions;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class ModifyUnitViewModel : INotifyPropertyChanged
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

        private Guid _ID = Guid.Empty;
        public Guid ID
        {
            get
            {
                return _ID;
            }
            set
            {
                if (value != _ID)
                {
                    _ID = value;
                    OnProp();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public ModifyUnitViewModel()
        {
            LoadUnit();
        }

        private void LoadUnit()
        {
            FillStoreInFields(servicses.GetUnit(Shared.SelectedRowID) ?? new Unit());
        }

        private void FillStoreInFields(Unit unit)
        {
            this.UnitName = unit.Name??"";
            this.IsVisability = unit.Status ;
            this.ID = unit.ID;
        }

        public void Update()
        {
            Unit _unit = new Unit()
            {
                Name = this.UnitName,
                Status = this.IsVisability,
                ID = this.ID
            };
            this.IsDuplicateUnitName(_unit).
            servicses.UpdateUnit(_unit);
        }
    }
}

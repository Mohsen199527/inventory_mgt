using inventory.core.Application.company_usercase;
using inventory.core.Application.origin_usercase;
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
    public class ModifyCompanyViewModel : INotifyPropertyChanged
    {
        private readonly CompanyServices services = new CompanyServices(new CompanyService());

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

        public ModifyCompanyViewModel()
        {
            Load();
        }
        public void Update()
        {
            Company org = new Company()
            {
                ID = this.ID,
                Name = this.Name
            };
            services.UpdateCompany(org);
        }

        public void Load()
        {
            FillColorInFields(services.GetCompany(Shared.SelectedRowID) ?? new Company());
        }

        public void FillColorInFields(Company company)
        {
            this.ID = company.ID;
            this.Name = company.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

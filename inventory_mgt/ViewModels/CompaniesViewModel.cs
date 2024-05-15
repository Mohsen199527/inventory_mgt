using inventory.core.Application.color_usercase;
using inventory.core.Application.company_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class CompaniesViewModel : INotifyPropertyChanged
    {
        private readonly CompanyServices services = new CompanyServices(new CompanyService());
        private List<Company> _companies = new List<Company>();
        public List<Company> Companies
        {
            get
            {
                return _companies;
            }
            set
            {
                _companies = value;
                OnProp();
            }
        }

        public CompaniesViewModel()
        {
            LoadCompanies();
        }

        public void LoadCompanies()
        {
            Companies = services.GetCompanies();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

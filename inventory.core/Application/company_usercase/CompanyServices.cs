using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.company_usercase
{
    public class CompanyServices : ICompanyServices
    {
        private readonly IRepositoryCompany _repositoryCompany;

        public CompanyServices(IRepositoryCompany repositoryCompany)
        {
            _repositoryCompany = repositoryCompany;
        }
        public bool AddCompany(Company company)
        {
            return _repositoryCompany.AddCompany(company);
        }

        public bool DeleteCompany(Company company)
        {
            return _repositoryCompany.DeleteCompany(company);
        }

        public List<Company> GetCompanies()
        {
            return _repositoryCompany.GetCompanies();
        }

        public Company? GetCompany(Guid ID)
        {
            return _repositoryCompany.GetCompany(ID);
        }

        public bool UpdateCompany(Company company)
        {
            return _repositoryCompany.UpdateCompany(company);
        }
    }
}

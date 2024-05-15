using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.company_usercase
{
    public interface IRepositoryCompany
    {
        bool AddCompany(Company company);
        bool DeleteCompany(Company company);
        bool UpdateCompany(Company company);
        Company? GetCompany(Guid ID);
        List<Company> GetCompanies();
    }
}

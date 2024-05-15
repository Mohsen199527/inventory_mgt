using inventory.core.Application.company_usercase;
using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class CompanyService : IRepositoryCompany
    {
        public bool AddCompany(Company company)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Companies.Add(company);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteCompany(Company company)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    _db.Companies.Remove(company);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Company> GetCompanies()
        {
            return new AppDBContext().Companies.ToList();
        }

        public Company? GetCompany(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Companies.SingleOrDefault(n => n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Company();
            }
        }

        public bool UpdateCompany(Company company)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    var _itmc = _db.Companies.SingleOrDefault(_ => _.ID == company.ID);
                    _itmc!.Name = company.Name;
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

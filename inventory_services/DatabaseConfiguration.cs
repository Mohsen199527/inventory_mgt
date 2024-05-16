using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class DatabaseConfiguration
    {
        public string? DatabaseName { get; set; }
        public string? ServerName { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public bool Authentication { get; set; }

        public string ConnectionString
        {
            get 
            {
                return  Authentication?$"Data Source={ServerName};Initial Catalog={DatabaseName};User ID={UserName};Password={Password};"
                       : $"Data Source={ServerName};Initial Catalog={DatabaseName};Integrated Security=True;TrustServerCertificate=True;";
            }
        }

    }
}

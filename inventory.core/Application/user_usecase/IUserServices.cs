using inventory.core.Models;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.user_usecase
{
    public interface IUserServices
    {
        List<Models.User> GetUsers();
        Models.User? Login(Models.User usr);
        bool Logout(Models.User usr);
        bool AddUser(Models.User usr);
        bool UpdateUser(Models.User usr);
        Task<bool> UpdatePassword(Models.User usr , string? Password);
    }
}

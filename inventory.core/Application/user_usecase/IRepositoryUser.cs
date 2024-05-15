using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.user_usecase
{
    public interface IRepositoryUser
    {
        List<User> GetUsers();
        User? Login(User usr);
        bool Logout(User usr);
        bool AddUser(User usr);
        bool UpdateUser(User usr);
        Task<bool> UpdatePassword(User usr , string? Password);
    }
}

using inventory.core.Models;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.user_usecase
{
    public class UserServices : IUserServices
    {
        private readonly IRepositoryUser repositoryUser;

        public UserServices(IRepositoryUser repositoryUser)
        {
            this.repositoryUser = repositoryUser;
        }
        public bool AddUser(Models.User usr)
        {
            return repositoryUser.AddUser(usr);
        }

        public List<Models.User> GetUsers()
        {
            return repositoryUser.GetUsers();
        }

        public Models.User? Login(Models.User usr)
        {
            return repositoryUser.Login(usr);
        }

        public bool Logout(Models.User usr)
        {
            return repositoryUser.Logout(usr);
        }

        public Task<bool> UpdatePassword(Models.User usr, string? Password)
        {
            return repositoryUser.UpdatePassword(usr,Password);
        }

        public bool UpdateUser(Models.User usr)
        {
            return repositoryUser.UpdateUser(usr);
        }
    }
}

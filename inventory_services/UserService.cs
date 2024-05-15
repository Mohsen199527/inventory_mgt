using inventory.core.Application.user_usecase;
using inventory.core.Models;
using Microsoft.EntityFrameworkCore;

namespace inventory.services
{
    public class UserService : IRepositoryUser 
    {
        public bool AddUser(User usr)
        {
            try
            {
            using (var _db = new AppDBContext())
            {
                    _db.Users.Add(usr);
                    _db.SaveChanges();
                    return true;
            }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<User> GetUsers()
        {
            throw new NotImplementedException();
        }

        public User? Login(User usr)
        {
            using (var _db = new AppDBContext())
            {
                return _db.Users.SingleOrDefault(_=> _.Name == usr.Name && _.Password == usr.Password);
            }
        }

        public bool Logout(User usr)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdatePassword(User usr , string? Password)
        {
            using(var _db = new AppDBContext())
            {
                var _usr = await _db.Users.SingleOrDefaultAsync(n => n.id == usr.id);
                _usr!.Password = Password;
                await _db.SaveChangesAsync();
                return true;
            }
        }

        public bool UpdateUser(User usr)
        {
            throw new NotImplementedException();
        }
    }
}

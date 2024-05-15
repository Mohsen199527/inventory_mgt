using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services.Validation
{
    public class UserValidation
    {
        public UserValidation()
        {
            
        }
        public static bool IsDuplicateUserName(string userName)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Users.Any(n => n.Name == userName);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static async Task<bool> IsDuplicateUserNameAsync(string userName)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return await _db.Users.AnyAsync(n => n.Name == userName);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

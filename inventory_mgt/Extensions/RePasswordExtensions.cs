using inventory_mgt.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.Extensions
{
    public static class RePasswordExtensions
    {
        public static RePasswordViewModel CheckPasswordMatch(this RePasswordViewModel vm)
        {
            if (vm.NewPassword != vm.ReNewPassword)
            {
                throw new Exception("كلمة السر غير متطابقة");
            }
            return vm;
        }

        public static RePasswordViewModel IsValidateCurrentPassword(this RePasswordViewModel vm) 
        {
            if (string.IsNullOrWhiteSpace(vm.CurrentPassword))
            {
                throw new Exception("ادخل كلمة السر الحالية");
            }
            else if (Shared.User.Password != vm.CurrentPassword)
            {
                throw new Exception("كلمة سر الحالية غير صحيحة");
            }
            return vm;
        }
    }
}

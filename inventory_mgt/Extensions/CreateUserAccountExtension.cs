using inventory_mgt.ViewModels;
using inventory.services.Validation;

namespace inventory_mgt.Extensions
{
    public static class CreateUserAccountExtension
    {

        public static CreateUserAccountViewModel PasswordMatch(this CreateUserAccountViewModel vm)
        {
            if (vm.Password != vm.RePassword) { throw new Exception("كلمة السر غير متطابقة"); }
            return vm;
        }

        public static CreateUserAccountViewModel IsDuplicateName(this CreateUserAccountViewModel vm)
        {
            if (UserValidation.IsDuplicateUserName(vm.UserName!))
            {
                throw new Exception("اسم المستخدم المدخل موجود مسبقا");
            }
            return vm;
        }

    }
}

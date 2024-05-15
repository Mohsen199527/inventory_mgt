using inventory.core.Application.user_usecase;
using inventory.services;
using inventory.core.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class LoginViewModel:INotifyPropertyChanged
    {
       private readonly UserServices Services = new UserServices(new UserService());
        private string? _UserName = null;
       public string? UserName 
        {
            get { return _UserName; }
            set{ if (_UserName != value)
                {
                    _UserName = value;
                    OnProp();
                }
            }
        }    
        private string? _Password = null;
        public string? Password 
        {
            get { return _Password; }
            set
            {
                if (_Password != value)
                {
                    _Password = value;
                    OnProp();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this , new PropertyChangedEventArgs(propertyName));
        }

        public void Login()
        {
            Shared.NavigationFrame!.AllowTransitionAnimation = DevExpress.Utils.DefaultBoolean.True;
            var _result = Services.Login(new User() { Name = UserName, Password = Password });
            if (_result == null) 
            { 
                throw new Exception("خطا في تسجيل الدخول"); 
            }
            else
            {
                Shared.User = _result;
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[1];
            }

            //var appSetting = AppSettings.Settings();
            //appSetting.DatabaseConfiguration.DatabaseName = "SalesMngtDB";
            //appSetting.DatabaseConfiguration.ServerName = "MOHSEN-ANSARI";
            //appSetting.DatabaseConfiguration.UserName = "sa";
            //appSetting.DatabaseConfiguration.Password = "123";
            //appSetting.DatabaseConfiguration.Authentication = true;
            //appSetting.Save();
        }

    }
}

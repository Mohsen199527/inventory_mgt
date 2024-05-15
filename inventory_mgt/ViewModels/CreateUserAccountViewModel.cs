using inventory.core.Application.user_usecase;
using inventory.services;
using inventory_mgt.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class CreateUserAccountViewModel : INotifyPropertyChanged
    {
        private readonly UserServices Services = new UserServices(new UserService());
        private string? _UserName = string.Empty;
        public string? UserName 
        {
            get
            {
                return _UserName;
            }
            set
            {
                if (_UserName != value)
                {
                    _UserName = value;
                    OnProp();
                }
            }
        }

        private string? _Password = string.Empty;
        public string? Password
        {
            get
            {
                return _Password;
            }
            set
            {
                if (_Password != value)
                {
                    _Password = value;
                    OnProp();
                }
            }
        }

        private string? _RePassword = string.Empty;
        public string? RePassword
        {
            get
            {
                return _RePassword;
            }
            set
            {
                if (_RePassword != value)
                {
                    _RePassword = value;
                    OnProp();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void CreateUserAccount()
        {
            this.IsDuplicateName().
                    PasswordMatch();
            Services.AddUser(new inventory.core.Models.User() { Name = _UserName, Password = _Password , Status = true });
        }
    

    }
}

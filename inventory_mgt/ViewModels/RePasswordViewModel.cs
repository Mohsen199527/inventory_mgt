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
    public class RePasswordViewModel : INotifyPropertyChanged
    {
        private readonly UserServices Services = new UserServices(new UserService());


        private string? _CurrentPassword = string.Empty;
        public string? CurrentPassword
        {
            get
            {
                return _CurrentPassword;
            }
            set
            {
                if (_CurrentPassword != value)
                {
                    _CurrentPassword = value;
                    OnProp();
                }
            }
        }

        private string? _NewPassword = string.Empty;
        public string? NewPassword
        {
            get
            {
                return _NewPassword;
            }
            set
            {
                if (_NewPassword != value)
                {
                    _NewPassword = value;
                    OnProp();
                }
            }
        }

        private string? _ReNewPassword = string.Empty;
        public string? ReNewPassword
        {
            get
            {
                return _ReNewPassword;
            }
            set
            {
                if (_ReNewPassword != value)
                {
                    _ReNewPassword = value;
                    OnProp();
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Save()
        {
            this.IsValidateCurrentPassword().
                CheckPasswordMatch();
            Services.UpdatePassword(Shared.User, NewPassword);
        }

    }
}

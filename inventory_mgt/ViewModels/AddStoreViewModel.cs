using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using inventory.core.Application.store_usercase;
using inventory.core.Models;
using inventory_mgt.Extensions;

namespace inventory_mgt.ViewModels;

public class AddStoreViewModel : INotifyPropertyChanged
{
    private readonly StoreServicses servicses = new StoreServicses(new StoreService()) ;
    private string _StoreName = string.Empty;
    public string StoreName 
    { 
        get 
        { 
            return _StoreName;
        }
        set
        {
            if(_StoreName != value)
            {
                _StoreName = value;
                OnProp();
            }
        }
    }

    private string _Address = string.Empty;
    public string Address
    {
        get
        {
            return _Address;
        }
        set
        {
            if (_Address != value)
            {
                _Address = value;
                OnProp();
            }
        }
    }

    private string _PhoneNumber = string.Empty;
    public string PhoneNumber
    {
        get
        {
            return _PhoneNumber;
        }
        set
        {
            if (_PhoneNumber != value)
            {
                _PhoneNumber = value;
                OnProp();
            }
        }
    }

    private string _Email = string.Empty;
    public string Email
    {
        get
        {
            return _Email;
        }
        set
        {
            if (_Email != value)
            {
                _Email = value;
                OnProp();
            }
        }
    }

    private bool _HasWhatsapp;
    public bool HasWhatsapp
    {
        get
        {
            return _HasWhatsapp;
        }
        set
        {
            if (_HasWhatsapp != value)
            {
                _HasWhatsapp = value;
                OnProp();
            }
        }
    }

    private bool _HasTelegram;
    public bool HasTelegram
    {
        get
        {
            return _HasTelegram;
        }
        set
        {
            if (_HasTelegram != value)
            {
                _HasTelegram = value;
                OnProp();
            }
        }
    }

    private bool _HasViber;
    public bool HasViber
    {
        get
        {
            return _HasViber;
        }
        set
        {
            if (_HasViber != value)
            {
                _HasViber = value;
                OnProp();
            }
        }
    }

    private bool _IsUserd;
    public bool IsUsed
    {
        get
        {
            return _IsUserd;
        }
        set
        {
            if (_IsUserd != value)
            {
                _IsUserd = value;
                OnProp();
            }
        }
    }


    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnProp([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public void AddStore()
    {
        Store _store = new Store()
        {
            Email = this.Email,
            HasTelegram = this.HasTelegram,
            HasViber = this.HasViber,
            HasWhatsapp = this.HasWhatsapp,
            IsUsed = this.IsUsed,
            Name = this.StoreName,
            PhoneNumber = this.PhoneNumber,
            Address = this.Address
        };
        this.IsDuplicateStoreName(_store).IsDuplicatePhoneNumber(_store).
        servicses.AddStore(_store);
    }

}

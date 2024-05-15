using inventory.core.Application.store_usercase;
using inventory.core.Models;
using inventory.services;
using inventory_mgt.Extensions;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class ModifyStoreViewModel : INotifyPropertyChanged
    {
        private readonly StoreServicses servicses = new StoreServicses(new StoreService());
        private string _StoreName = string.Empty;
        public string StoreName
        {
            get
            {
                return _StoreName;
            }
            set
            {
                if (_StoreName != value)
                {
                    _StoreName = value;
                    OnProp();
                }
            }
        }

        private Guid _ID = Guid.Empty;
        public Guid ID
        {
            get
            {
                return _ID;
            }
            set
            {
                if (_ID != value)
                {
                    _ID = value;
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

        public ModifyStoreViewModel()
        {
            LoadStore();
        }

        private void LoadStore()
        {
            FillStoreInFields(servicses.GetStore(Shared.SelectedRowID)?? new Store());
        }

        private void FillStoreInFields (Store store)
        { 
            this.HasViber = store.HasViber;
            this.PhoneNumber = store.PhoneNumber ?? "";
            this.Address = store.Address ?? "";
            this.Email = store.Email ?? "";
            this.HasTelegram = store.HasTelegram;
            this.HasViber = store.HasViber;
            this.HasWhatsapp = store.HasWhatsapp;
            this.IsUsed = store.IsUsed;
            this.StoreName = store.Name ?? "";
            this.ID = store.ID;
        }

        public void Update()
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
                Address = this.Address,
                ID = this.ID
            };
            this.IsDuplicateStoreName(_store).IsDuplicatePhoneNumber(_store);
            servicses.UpdateStore(_store);
        }
    }
}

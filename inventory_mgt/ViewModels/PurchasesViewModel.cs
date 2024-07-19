using DevExpress.XtraScheduler.Commands;
using inventory.core.Application.item_usercase;
using inventory.core.Application.purchase_usercase;
using inventory.core.Models;
using inventory.services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class PurchasesViewModel : INotifyPropertyChanged
    {
        private readonly PurchaseServices services = new PurchaseServices(new PurchaseService());
        private BindingList<Purchase>? _purchases;
        public BindingList<Purchase>? Purchases 
        {
            get
            {
                return _purchases;
            }
            set
            {
                _purchases = value;
                OnPropertyChanged(nameof(Purchases));
            }
        }

        public PurchasesViewModel()
        {
            Load();
        }

        public void Load()
        {
            Purchases = new BindingList<Purchase>(services.GetPurchases());
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}

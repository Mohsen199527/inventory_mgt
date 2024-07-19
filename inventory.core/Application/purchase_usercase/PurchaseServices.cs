using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.purchase_usercase
{
    public class PurchaseServices : IPurchaseServices
    {
        public IRepoPurchase _repoPurchase { get; }
        public PurchaseServices(IRepoPurchase repoPurchase)
        {
            _repoPurchase = repoPurchase;
        }

        public bool AddPurchase(Purchase purchase)
        {
            return _repoPurchase.AddPurchase(purchase);
        }

        public bool DeletePurchase(Purchase purchase)
        {
            return _repoPurchase.DeletePurchase(purchase);
        }

        public Purchase? GetPurchase(Guid ID)
        {
            return _repoPurchase.GetPurchase(ID);
        }

        public List<Purchase> GetPurchases()
        {
            return _repoPurchase.GetPurchases();
        }

        public bool UpdatePurchase(Purchase purchase)
        {
            return _repoPurchase.UpdatePurchase(purchase);
        }
    }
}

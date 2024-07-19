using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.purchase_usercase
{
    public interface IPurchaseServices
    {
        bool AddPurchase(Purchase purchase);
        bool DeletePurchase(Purchase purchase);
        bool UpdatePurchase(Purchase purchase);
        Purchase? GetPurchase(Guid ID);
        List<Purchase> GetPurchases();
    }
}

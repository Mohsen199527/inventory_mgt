using inventory.core.Application.purchase_usercase;
using inventory.core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.services
{
    public class PurchaseService : IRepoPurchase
    {
        public bool AddPurchase(Purchase purchase)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    purchase.Total = purchase.PurchaseLines!.Sum(n => n.Quantity * n.Price);
                    _db.Purchases.Attach(purchase);
                    _db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Log the detailed error message
                Debug.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public bool DeletePurchase(Purchase purchase)
        {
            try
            {
                using (AppDBContext _db = new AppDBContext())
                {
                    _db.Purchases.Remove(purchase);
                    _db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Purchase? GetPurchase(Guid ID)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    return _db.Purchases?
                        .Include(n=> n.PurchaseLines)?
                        .ThenInclude(n=> n.Purchase)
                        .FirstOrDefault(n=> n.ID == ID);
                }
            }
            catch (Exception)
            {
                return new Purchase();
            }
        }

        public List<Purchase> GetPurchases()
        {
            return new AppDBContext().
                Purchases.
                Include(n => n.PurchaseLines).
                ToList();
        }

        public bool UpdatePurchase(Purchase purchase)
        {
            try
            {
                using (AppDBContext _db = new AppDBContext())
                {
                    if (_db.Purchases.Any(n => n.ID == purchase.ID))
                    {
                        Purchase _purchase = _db.Purchases.FirstOrDefault(n=> n.ID == purchase.ID)!;
                        _purchase.PostPaid = purchase.PostPaid;
                        _purchase.InvoiceDate = purchase.InvoiceDate;
                        _purchase.Code = purchase.Code;
                        _purchase.Details = purchase.Details;
                        _purchase.PurchaseLines = purchase.PurchaseLines;
                        _purchase.Total = _purchase.PurchaseLines?.Sum(n => n.Quantity * n.Price) ?? 0;
                        _db.SaveChanges();
                    }
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}

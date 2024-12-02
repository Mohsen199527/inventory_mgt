using inventory_mgt.Pages;
using inventory_mgt.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.Extensions
{
    public static class AddPurchaseExtension
    {
        public static AddPurchaseViewModel IsNullPurchaseCode(this AddPurchaseViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.PurchaseCode))
            {
                throw new Exception("حقل رمز الفاتورة فارغ");
            }
                return vm;
        }

        public static AddPurchaseViewModel IsEmptyPurchase(this AddPurchaseViewModel vm)
        {
            if(vm.PurchaseLines?.Count <= 0)
            {
                throw new Exception("الفاتورة لا تحتوي على اي صنف او خدمة");
            }
            return vm;
        }

        public static AddPurchaseViewModel IsLinesHasStore(this AddPurchaseViewModel vm)
        {
            if (vm.PurchaseLines?.Any(n=> n.Store is null)??true)
            {
                throw new Exception("احد الاصناف لا يحتوي على مخزن");
            }
            return vm;
        }

        public static AddPurchaseViewModel IsPaid(this AddPurchaseViewModel vm)
        {
            if (vm.PostPaid)
            {

            }
            return vm;
        }

    }
}

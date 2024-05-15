using inventory.core.Models;
namespace inventory.services.Validation
{
    public class ItemValidation
    {
        public static bool IsDuplicateItem(Item item)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    if (item?.HasVariant is false)
                    {
                        return _db.Items.Any(n => (n.Name == item.Name || n.SKU == item.SKU) && (item.ID == Guid.Empty || n.ID != item.ID));
                    }
                    else
                    {
                        return _db.Items.Any(n => (n.Name == item!.Name && n.SKU == item.SKU && n.ColorID == item.ColorID && n.SizeID == item.SizeID) && (item.ID == Guid.Empty || n.ID != item.ID));
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsDuplicateItemUnit(Item item)
        {
            try
            {
                using (var _db = new AppDBContext())
                {
                    if (item.Units != null)
                    {
                        foreach (var itmUnt in item.Units)
                        {
                            if ( !string.IsNullOrWhiteSpace(itmUnt.BarCode) && (_db.Items.Any(n => n.Barcode == itmUnt.BarCode && (n.ID != item.ID )) ||
                                _db.ItemUnits.Any(n => n.BarCode == itmUnt.BarCode && n.ID != itmUnt.ID)))
                            {
                                return true;
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }          
        }


    }
}

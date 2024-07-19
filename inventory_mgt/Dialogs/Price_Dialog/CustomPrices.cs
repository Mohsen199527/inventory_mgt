using DevExpress.Mvvm.Native;
using inventory.core.Models;
using System.ComponentModel;

namespace inventory_mgt.Dialogs.Price_Dialog
{
    public partial class CustomizePrices : DevExpress.XtraEditors.XtraUserControl
    {
        private ItemUnit? _itemUnit;
        public CustomizePrices()
        {
            InitializeComponent();
        }
        public CustomizePrices(ItemUnit? ItemUnit, BindingList<PriceName>? PriceNames)
        {
            InitializeComponent();
            InitEvent();
            InitBinding(ItemUnit, PriceNames);
        }

        private void InitBinding(ItemUnit? ItemUnit, BindingList<PriceName>? PriceNames)
        {
            repoLkpPriceName.DataSource = PriceNames;
            _itemUnit = ItemUnit;
            gcPrices.DataSource = new BindingList<Price>(_itemUnit?.Prices?.ToList() ?? new List<Price>());
        }

        private void InitEvent()
        {
            btnBack.Click += (object? sender, EventArgs e) =>
            {
                if (_itemUnit is not null)
                    _itemUnit.Prices = (ICollection<Price>)gcPrices.DataSource;
                Shared.CloseDialog(this);
            };
            repoBtnDelete.ButtonClick += (object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e) =>
            {
                gridView1.DeleteSelectedRows();
            };
            repoDefault.EditValueChanged += (object? sender, EventArgs e) =>
            {
                try
                {
                    if ((bool)((DevExpress.XtraEditors.Controls.ChangingEventArgs)e).OldValue == true)
                        return;
                    ((ICollection<Price>)gcPrices.DataSource).
                    Where(n => n.PriceNameID != ((Price)gridView1.GetRow(gridView1.FocusedRowHandle)).PriceNameID).
                    ForEach(n => { n.Default = false; });
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.ToString());
                }
            };
            repoLkpPriceName.EditValueChanged += (object? sender, EventArgs e) =>
            {

            };
            gridView1.ValidateRow += (object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e) =>
            {
                try
                {
                    if (((ICollection<Price>)gcPrices.DataSource).GroupBy(n => n.PriceNameID).Any(n => n.Count() > 1))
                    {
                        e.Valid = false;
                        throw new Exception("السعر موجود مسبقا");
                    }
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }
            };
            gridView1.InvalidRowException += (object sender, DevExpress.XtraGrid.Views.Base.InvalidRowExceptionEventArgs e) =>
            {
                e.ExceptionMode = DevExpress.XtraEditors.Controls.ExceptionMode.NoAction;
            };
            gridView1.KeyDown += (object? sender, KeyEventArgs e) =>
            
            {
                if (e.KeyData == Keys.Escape && gridView1.ValidateEditor())
                    e.SuppressKeyPress = true;
                else
                    e.SuppressKeyPress = false;
            };
        }
    }
}

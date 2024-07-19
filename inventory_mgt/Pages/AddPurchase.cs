using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using inventory.core.Models;
using inventory_mgt.ViewModels;
using System.Linq.Expressions;

namespace inventory_mgt.Pages
{
    public partial class AddPurchase : DevExpress.XtraEditors.XtraUserControl
    {
        private AddPurchaseViewModel ViewModel = new AddPurchaseViewModel();

        public Action? Back_Action { get; }

        public AddPurchase(Action? Back_Action)
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
            gridView1.OptionsView.ShowIndicator = true;
            this.Back_Action = Back_Action;
        }

        private void InitEvent()
        {
            gridView1.CellValueChanged += GridView1_CellValueChanged;
            gridView1.CustomRowCellEdit += GridView1_CustomRowCellEdit;
            gridView1.CustomUnboundColumnData += GridView1_CustomUnboundColumnData;
            gridView1.CustomDrawRowIndicator += GridView1_CustomDrawRowIndicator;
            Buttons_UI.ButtonClick += Buttons_UI_Click;
        }

        private void Buttons_UI_Click(object sender, ButtonEventArgs e)
        {
                try
                {
                    switch ((Int16)e.Button.Properties.Tag)
                    {
                        case (Int16)ButtonUI.Add:
                            ViewModel.Save();
                            Back_Action?.Invoke();
                            Shared.ShowMessage("تم اضافة صنف");
                            this.Dispose();
                            break;
                        case (Int16)ButtonUI.Cancel:
                            Back_Action?.Invoke();
                            this.Dispose();
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }
        }

        private void InitBinding()
        {
            txtDate.DataBindings?.Add(nameof(txtDate.EditValue), ViewModel, nameof(ViewModel.PurchaseInvoice), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCode.DataBindings?.Add(nameof(txtCode.EditValue), ViewModel, nameof(ViewModel.PurchaseCode), true, DataSourceUpdateMode.OnPropertyChanged);
            tglIsPaid.DataBindings?.Add(nameof(tglIsPaid.EditValue), ViewModel, nameof(ViewModel.PostPaid), true, DataSourceUpdateMode.OnPropertyChanged);
            txtDetails.DataBindings?.Add(nameof(txtDetails.EditValue), ViewModel, nameof(ViewModel.Details), true, DataSourceUpdateMode.OnPropertyChanged);
            gcPurhcaseLines.DataBindings?.Add(nameof(gcPurhcaseLines.DataSource), ViewModel, nameof(ViewModel.PurchaseLines), true, DataSourceUpdateMode.OnPropertyChanged);
            reposlkpItem.DataBindings?.Add(nameof(reposlkpItem.DataSource), ViewModel, nameof(ViewModel.Items), true, DataSourceUpdateMode.OnPropertyChanged);
            reposlkpStore.DataBindings?.Add(nameof(reposlkpStore.DataSource), ViewModel, nameof(ViewModel.Stores), true, DataSourceUpdateMode.OnPropertyChanged);
            reposlkpUnit.DataBindings?.Add(nameof(reposlkpUnit.DataSource), ViewModel, nameof(ViewModel.Units), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void GridView1_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (e.RowHandle >= 0)
                e.Info.DisplayText = (e.RowHandle+1).ToString();
        }

        private void GridView1_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            if (e.Column.Name == cBarCode.Name && gridView1.FocusedRowHandle < 0 && e.IsSetData)
            {
                ViewModel.GetItem((PurchaseLine)e.Row, (string)e.Value);
            }
        }

        private void GridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            if (e.Column.Name == cItemUnit.Name && ((PurchaseLine)gridView1.GetRow(e.RowHandle)) is not null)
            {
                e.RepositoryItem = InvoiceRepositoryBuilder<RepositoryItemSearchLookUpEdit>.Init()?.
                    Set(n => n.NullText, "اختر وحدة")?.
                    Set(n=> n.DisplayMember, "UnitName")?.
                    Set(n=> n.ValueMember , "ItemUnit")?.
                    Set(n=> n.DataSource , ViewModel.GetItemUnits((PurchaseLine)gridView1.GetRow(e.RowHandle)))?.
                    Set(n=> n.PopupView,gridView2)?.
                    Get();
            }
            else if(e.Column.Name == cStore.Name)
            {
                e.RepositoryItem = InvoiceRepositoryBuilder<RepositoryItemSearchLookUpEdit>.Init()?.
                    Set(n => n.NullText, "اختر مخزن")?.
                    Set(n => n.DisplayMember, "Name")?.
                    Set(n => n.ValueMember, "Store")?.
                    Set(n => n.DataSource, ViewModel.Stores ?? new())?.
                    Set(n => n.PopupView, reposlkpGvStore)?.
                    Get();
            }
            else if (e.Column.Name == cSellPrice.Name)
            {

                   var _pcc = new PopupContainerControl();

                //// 
                // cSellPriceView
                // 
                var cSellPriceView1 = new GridColumn();
                cSellPriceView1.Caption = "القيمة";
                cSellPriceView1.FieldName = "Value";
                cSellPriceView1.Name = "cSellPriceView";
                cSellPriceView1.Visible = true;
                cSellPriceView1.VisibleIndex = 2;
                // 
                // cDiscountValueView
                // 
                var cDiscountValueView1 = new GridColumn();
                cDiscountValueView1.Caption = "قيمة التخفيض";
                cDiscountValueView1.FieldName = "Discount";
                cDiscountValueView1.Name = "cDiscountValueView";
                cDiscountValueView1.Visible = true;
                cDiscountValueView1.VisibleIndex = 3;
                // 
                // cDiscountedPriceValueView
                // 
                var cDiscountedPriceValueView1 = new GridColumn();
                cDiscountedPriceValueView1.Caption = "القيمة بعد التخفيض";
                cDiscountedPriceValueView1.FieldName = "DiscountedPrice";
                cDiscountedPriceValueView1.Name = "cDiscountedPriceValueView";
                cDiscountedPriceValueView1.Visible = true;
                cDiscountedPriceValueView1.VisibleIndex = 4;
                //
                //  
                //
                var cUnitNameValueView1 = new GridColumn();
                cUnitNameValueView1.Caption = "الوحدة";
                cUnitNameValueView1.FieldName = "ItemUnit.UnitName";
                cUnitNameValueView1.Name = "cPriceNameValueView1";
                cUnitNameValueView1.Visible = true;
                cUnitNameValueView1.VisibleIndex = 0;


                // 
                // cPriceNameView
                // 
                var cPriceNameView1 = new GridColumn();
                cPriceNameView1.Caption = "السعر";
                cPriceNameView1.FieldName = "PriceName.Name";
                cPriceNameView1.Name = "cPriceNameView";
                cPriceNameView1.OptionsColumn.AllowEdit = false;
                cPriceNameView1.Visible = true;
                cPriceNameView1.VisibleIndex = 1;

                var repoGvP = new GridView(); 
                repoGvP.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cSellPriceView1, cDiscountValueView1, cDiscountedPriceValueView1, cPriceNameView1 , cUnitNameValueView1 });
                repoGvP.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
                repoGvP.OptionsDetail.ShowEmbeddedDetailIndent = DevExpress.Utils.DefaultBoolean.False;
                repoGvP.OptionsSelection.EnableAppearanceFocusedCell = false;
                repoGvP.OptionsView.ShowGroupPanel = false;
                repoGvP.OptionsView.ShowIndicator = false;

                var gc = new GridControl();
                _pcc.Controls.Add(gc);
                gc.DataSource = ViewModel.GetPrices((PurchaseLine)gridView1.GetRow(e.RowHandle));
                
                gc.MainView = repoGvP;
                gc.Dock = DockStyle.Fill;
                _pcc.Dock = DockStyle.Fill;
                _pcc.Width = 400;

                var _repo = new RepositoryItemPopupContainerEdit();
                _repo.PopupControl = _pcc;
                _repo.PopupWidthMode = PopupWidthMode.ContentWidth;
                _repo.PopupSizeable = true;
                _repo.PopupFormSize = new System.Drawing.Size(700, 300);
                e.RepositoryItem = _repo;
                //e.RepositoryItem = InvoiceRepositoryBuilder<GridView>.
                //    Init()?.
                //    Set(n=> n.DataSource , ViewModel.GetPrices((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle))).
                //    Set(n=> )
            }
            }

        private void GridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == cItemName.Name) //&& e.RowHandle < 0 )
            {
                ViewModel.SetDefualtItemUnit((PurchaseLine)gridView1.GetRow(gridView1.FocusedRowHandle));
                gridView1.RefreshData();             
            }
        }

        private enum ButtonUI
        {
            Add = 1,
            Cancel = 2,
        }
    }

 

    public class InvoiceRepositoryBuilder<T> where T : class , new()
    {
        private static T? _instance;
        private static InvoiceRepositoryBuilder<T>? _instanceBuilder;
        public static InvoiceRepositoryBuilder<T>? Init()
        {
            _instance = new T();
            _instanceBuilder = new InvoiceRepositoryBuilder<T>(); 
            return _instanceBuilder;
        }
        public T? Get()
        {
            return _instance;
        }



    }

    public static class InvoiceRepositoryExtension
    {
        public static InvoiceRepositoryBuilder<T>? Set<T, TProp>(this InvoiceRepositoryBuilder<T> t, Expression<Func<T, TProp>> tExpr, object value) where T : class, new() where TProp : class
        {
            if (tExpr.Body is MemberExpression memberExpression && memberExpression.Member is System.Reflection.PropertyInfo propertyInfo)
            {
                var propName = propertyInfo?.Name;
                Console.WriteLine($"Property Name: {propName}");
                propertyInfo?.SetValue(t.Get(), value);
            }
            else
            {
                throw new ArgumentException("Expression must be a property expression");
            }
            return t;
        }

        public static InvoiceRepositoryBuilder<T>? Func<T, TMethod>(this InvoiceRepositoryBuilder<T> t, Expression<Func<T, TMethod>> tExpr, object value ) where T : class, new() where TMethod : class
        {
            if (tExpr.Body is MemberExpression memberExpression && memberExpression.Member is System.Reflection.MethodInfo MethodInfo)
            {
                MethodInfo.Invoke(t.Get() , new object[] { value });
            }
            else
            {
                throw new ArgumentException("Expression must be a Method expression");
            }
            return t;
        }

    }

}

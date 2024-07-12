using DevExpress.Mvvm.Native;
using DevExpress.Utils.DirectXPaint;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraScheduler.Outlook.Interop;
using inventory.services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection.Emit;
using System.Diagnostics;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using inventory.core.Models;
using Microsoft.Toolkit.Uwp.Notifications;
using inventory_mgt.ViewModels;
using DevExpress.XtraRichEdit.Model;
using DevExpress.PivotGrid.QueryMode;
using DevExpress.Diagram.Core.Native.Generation;
using DevExpress.CodeParser;
using System.Linq.Expressions;

namespace inventory_mgt.Pages
{
    public partial class AddPurchase : DevExpress.XtraEditors.XtraUserControl
    {
        private AddPurchaseViewModel ViewModel = new AddPurchaseViewModel();
        public AddPurchase(Action? Back_Action)
        {
            InitializeComponent();
            gcItems.DataSource =new BindingList<inventory.core.Models.PurchaseLine>( new List<inventory.core.Models.PurchaseLine>());
            reposlkpItem.DataBindings?.Add(nameof(reposlkpItem.DataSource), ViewModel, nameof(ViewModel.Items), true, DataSourceUpdateMode.OnPropertyChanged);
            reposlkpStore.DataBindings?.Add(nameof(reposlkpStore.DataSource), ViewModel, nameof(ViewModel.Stores), true, DataSourceUpdateMode.OnPropertyChanged);
            reposlkpUnit.DataBindings?.Add(nameof(reposlkpUnit.DataSource), ViewModel, nameof(ViewModel.Units), true, DataSourceUpdateMode.OnPropertyChanged);
            gridView1.CellValueChanged += GridView1_CellValueChanged;
            gridView1.CustomRowCellEdit += GridView1_CustomRowCellEdit;
            gridView1.CustomUnboundColumnData += GridView1_CustomUnboundColumnData;
            gridView1.OptionsView.ShowIndicator = true;
            gridView1.CustomDrawRowIndicator += GridView1_CustomDrawRowIndicator;
            
            //gridView1.CustomRowCellEditForEditing += GridView1_CustomRowCellEditForEditing;
            //gridView1.Columns["Price"].Summary.Add(new GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Price", "sum = {0}"));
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
                var x = ((BindingList<inventory.core.Models.Item>)reposlkpItem.DataSource).FirstOrDefault(n => n.Units!.Any(m => m.BarCode?.ToString() == e.Value.ToString()));
                if (x != null)
                {
                    var _r = (inventory.core.Models.PurchaseLine)gridView1.GetRow(gridView1.FocusedRowHandle);
                    _r.Item = x;
                    _r.ItemUnit = x?.Units?.FirstOrDefault(n=>n.BarCode == e.Value.ToString()) ?? new();
                    gridView1.RefreshData();
                }
            }
        }

        private void GridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            if (e.Column.Name == cItemUnit.Name && ((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle)) is not null)
            {
                //var _rp = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
                //_rp.DataSource = ViewModel.GetItemUnits((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle)); //new BindingList<inventory.core.Models.ItemUnit>(((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle)).Item?.Units?.ToList() ?? new List<inventory.core.Models.ItemUnit>());
                //_rp.PopupView = gridView2;
                //_rp.AutoHeight = false;

                //_rp.NullText = "";
                //_rp.DisplayMember = "UnitName";
                //_rp.ValueMember = "ItemUnit";

                //e.RepositoryItem = _rp;
                //var _r = (inventory.core.Models.PurchaseLine)gridView1.GetRow(gridView1.FocusedRowHandle);
                //if (e.CellValue is not null)
                //{
                //    _r.ItemUnit = (inventory.core.Models.ItemUnit)e.CellValue;
                //}
                e.RepositoryItem = InvoiceRepositoryBuilder<RepositoryItemSearchLookUpEdit>.Init()?.
                    Set(n => n.NullText, "فارغ")?.
                    Set(n=> n.DisplayMember, "UnitName")?.
                    Set(n=> n.ValueMember , "ItemUnit")?.
                    Set(n=> n.DataSource , ViewModel.GetItemUnits((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle)))?.
                    Set(n=> n.PopupView,gridView2)?.
                    Get();
                //_rp.EditValueChanged += (s, ec) =>
                //{
                //    var _x = (inventory.core.Models.PurchaseLine)gridView1.GetRow(gridView1.FocusedRowHandle);
                //    _x.ItemUnit = _x.Item?.Units?.FirstOrDefault(n => n.ID.ToString() == ((DevExpress.XtraEditors.Controls.ChangingEventArgs)ec).OldValue.ToString());
                //    gridView1.RefreshData();
                //};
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

                //var purchaseLine = gridView1.GetRow(e.RowHandle) as inventory.core.Models.PurchaseLine;
                //if (purchaseLine?.Item != null)
                //{
                //    var prices = purchaseLine.Item?.Units?.SelectMany(unit => unit?.Prices!)?.ToList();
                //    gc.DataSource = new BindingList<inventory.core.Models.Price>(prices);
                //}

                //gc.DataSource = new BindingList<inventory.core.Models.Price>
                //    (((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle))?
                //    .Item?.Units?.SelectMany(n=> n.Prices).
                //    ToList() ?? new List<Price>());

                gc.DataSource = ViewModel.GetPrices((inventory.core.Models.PurchaseLine)gridView1.GetRow(e.RowHandle));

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
            }
            }

        private void GridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.Name == cItemName.Name) //&& e.RowHandle < 0 )
            {
                Debug.WriteLine(e.Value);
                var _r = (inventory.core.Models.PurchaseLine)gridView1.GetRow(gridView1.FocusedRowHandle);

                _r.ItemUnit = ((inventory.core.Models.Item)e.Value)?.Units?.FirstOrDefault() ?? new inventory.core.Models.ItemUnit();
                gridView1.RefreshData();
                
            }
        }

    }

 

    public class InvoiceRepositoryBuilder<T> where T : class , new()
    {
        private static T? _instance;
        private static InvoiceRepositoryBuilder<T>? _instanceBuilder;
        public static InvoiceRepositoryBuilder<T>? Init()
        {
            if (_instanceBuilder == null) 
            {
                _instance = new T();
                _instanceBuilder = new InvoiceRepositoryBuilder<T>(); 
            }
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
                var propName = propertyInfo.Name;
                Console.WriteLine($"Property Name: {propName}");

                // Create an instance of T and set the property value
                //var instance = new T();
                propertyInfo.SetValue(t.Get(), value);
            }
            else
            {
                throw new ArgumentException("Expression must be a property expression");
            }
            return t;
        }
    }

}

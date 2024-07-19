using System;
using DevExpress.XtraBars.Docking2010;

namespace inventory_mgt.Pages
{
    public partial class Purchases_pg : BasedPage
    {
        private ViewModels.PurchasesViewModel viewModel = new ViewModels.PurchasesViewModel();
        public Purchases_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
            InitTileBars();
        }

        private void InitBinding()
        {
            gcPurchases.DataBindings.Add(nameof(gcPurchases.DataSource), viewModel, nameof(viewModel.Purchases), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitTileBars()
        {
            
        }

        private void InitEvent()
        {
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
        }

        public override void Navigation_Back_ButtonClick(object sender, ButtonEventArgs e)
        {
            try
            {
                base.Navigation_Back_ButtonClick(sender, e);
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[1];
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }

        private void Buttons_UI_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            try
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonUI.AddPurchase:
                        AddPurchasePg.Controls.Add(new AddPurchase(Back) { Dock = DockStyle.Fill });
                        PurchaseNavigation.SelectedPage = AddPurchasePg;
                        break;
                    case (Int16)ButtonUI.ModifyPurchase:
                        GetSelectedRowID();
                        //EditItemPg.Controls.Add(new ModifyItem(Back) { Dock = DockStyle.Fill });
                        //navigationFrame1.SelectedPage = EditItemPg;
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

        private void GetSelectedRowID()
        {
            Shared.SelectedRowID = (Guid)gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ID");
        }

        private void Back()
        {
            PurchaseNavigation.SelectedPage = PurchasePg;
            viewModel.Load();
            gcPurchases.Refresh();
        }

        private enum ButtonUI
        {
            AddPurchase = 1,
            ModifyPurchase = 2,
        }

    }
}

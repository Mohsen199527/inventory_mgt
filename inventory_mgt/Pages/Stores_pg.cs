using DevExpress.XtraBars.Docking2010;
using inventory_mgt.Dialogs.Store;
using inventory_mgt.ViewModels;
namespace inventory_mgt.Pages
{
    public partial class Stores_pg : BasedPage
    {
        private readonly StoreViewModel viewModel = new StoreViewModel();
        public Stores_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }


        private void InitBinding()
        {
            gcStores.DataBindings.Add(nameof(gcStores.DataSource), viewModel, nameof(viewModel.Stores), true, DataSourceUpdateMode.OnPropertyChanged);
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
                    case (Int16)ButtonUI.AddStore:
                        Shared.ShowDialog<AddStore>();
                        viewModel.LoadStores();
                        gcStores.Refresh();
                        break;
                    case (Int16)ButtonUI.ModifyStore:
                        GetSelectedRowID();
                        Shared.ShowDialog<ModifyStore>();
                        viewModel.LoadStores();
                        gcStores.Refresh();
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

        private enum ButtonUI
        {
            AddStore = 1,
            ModifyStore = 2,
        }
    }
}

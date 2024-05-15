using DevExpress.XtraBars.Docking2010;
using inventory_mgt.Dialogs.Category;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Pages
{
    public partial class Categories_pg : BasedPage
    {
        private readonly CategoryViewModel viewModel = new CategoryViewModel();
        public Categories_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            gcCategories.DataBindings.Add(nameof(gcCategories.DataSource), viewModel, nameof(viewModel.Categories), true, DataSourceUpdateMode.OnPropertyChanged);
        }
        private void InitEvent()
        {
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
        }

        private void Buttons_UI_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            try
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonUI.AddCategory:
                        Shared.ShowDialog<AddCategory>();
                        viewModel.LoadCategories();
                        gcCategories.Refresh();
                        break;
                    case (Int16)ButtonUI.ModifyCategory:
                        GetSelectedRowID();
                        Shared.ShowDialog<ModifyCategory>();
                        viewModel.LoadCategories();
                        gcCategories.Refresh();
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

        private void GetSelectedRowID()
        {
            Shared.SelectedRowID = (Guid)gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ID");
        }

        private enum ButtonUI
        {
            AddCategory = 1,
            ModifyCategory = 2,
        }

    }
}

using DevExpress.XtraBars.Docking2010;
using inventory_mgt.Dialogs.Units;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Pages
{
    public partial class Units_pg : BasedPage
    {
        private readonly UnitViewModel viewModel = new UnitViewModel();
        public Units_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            gcUnits.DataBindings.Add(nameof(gcUnits.DataSource), viewModel, nameof(viewModel.Units), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
        }

        private void Buttons_UI_ButtonClick(object sender, ButtonEventArgs e)
        {
            try
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonUI.Add:
                        Shared.ShowDialog<AddUnit>();
                        viewModel.LoadUnits();
                        gcUnits.Refresh();
                        break;
                    case (Int16)ButtonUI.Modify:
                        GetSelectedRowID();
                        Shared.ShowDialog<ModifyUnit>();
                        viewModel.LoadUnits();
                        gcUnits.Refresh();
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
            try
            {
                Shared.SelectedRowID = (Guid)gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ID");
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

        private enum ButtonUI
        {
            Add = 1,
            Modify = 2,
        }

    }
}

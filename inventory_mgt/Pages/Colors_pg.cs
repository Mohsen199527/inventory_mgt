using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraEditors;
using inventory_mgt.Dialogs.Color_Dialog;
using inventory_mgt.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventory_mgt.Pages
{
    public partial class Colors_pg : BasedPage
    {
        private ColorsViewModel viewModel = new ColorsViewModel();
        public Colors_pg()
        {
            InitializeComponent();
            InitBinding();
            InitEvent();
        }

        private void InitBinding()
        {
            gcColors.DataBindings.Add(nameof(gcColors.DataSource), viewModel, nameof(viewModel.Colors), true, DataSourceUpdateMode.OnPropertyChanged);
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
                        Shared.ShowDialog<AddColor>();
                        viewModel.LoadColors();
                        gcColors.Refresh();
                        break;
                    case (Int16)ButtonUI.ModifyCategory:
                        GetSelectedRowID();
                        Shared.ShowDialog<ModifyColor>();
                        viewModel.LoadColors();
                        gcColors.Refresh();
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

using DevExpress.XtraEditors;
using inventory.core.Models;
using inventory_mgt.Dialogs.Category;
using inventory_mgt.Dialogs.Price_Dialog;
using inventory_mgt.Dialogs.Store;
using inventory_mgt.Dialogs.Units;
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
    public partial class ModifyItem : DevExpress.XtraEditors.XtraUserControl
    {
        private ModifyItemViewModel viewModel = new ModifyItemViewModel();
        private Action? back_action { get; set; }

        public ModifyItem(Action? Back_Action)
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
            back_action = Back_Action;
        }

        private void InitBinding()
        {
            txtItemName.DataBindings?.Add(nameof(txtItemName.Text), viewModel, nameof(viewModel.ItemName), true, DataSourceUpdateMode.OnPropertyChanged);
            txtCode.DataBindings?.Add(nameof(txtCode.Text), viewModel, nameof(viewModel.SKU), true, DataSourceUpdateMode.OnPropertyChanged);
            gridControl1.DataBindings?.Add(nameof(gridControl1.DataSource), viewModel, nameof(viewModel.ItemUnits), true, DataSourceUpdateMode.OnPropertyChanged);
            
            repoLkpUnitName.DataBindings?.Add(nameof(repoLkpUnitName.DataSource), viewModel, nameof(viewModel.Units), true, DataSourceUpdateMode.OnPropertyChanged);
            repoLkpPriceName.DataBindings?.Add(nameof(repoLkpPriceName.DataSource), viewModel, nameof(viewModel.PriceNames), true, DataSourceUpdateMode.OnPropertyChanged);
            
            lkpCategory.DataBindings?.Add(nameof(lkpCategory.DataSource), viewModel, nameof(viewModel.Categories), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpDefaultStore.DataBindings?.Add(nameof(lkpDefaultStore.DataSource), viewModel, nameof(viewModel.Stores), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpCategory.DataBindings?.Add(nameof(lkpCategory.EditValue), viewModel, nameof(viewModel.Category), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpDefaultStore.DataBindings?.Add(nameof(lkpDefaultStore.EditValue), viewModel, nameof(viewModel.DefaultStore), true, DataSourceUpdateMode.OnPropertyChanged);
            txtDetails.DataBindings?.Add(nameof(txtDetails.Text), viewModel, nameof(viewModel.Details), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpColors.DataBindings?.Add(nameof(lkpColors.DataSource), viewModel, nameof(viewModel.ItemColors), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpSize.DataBindings?.Add(nameof(lkpSize.DataSource), viewModel, nameof(viewModel.ItemSizes), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpColors.DataBindings?.Add(nameof(lkpColors.EditValue), viewModel, nameof(viewModel.ItemColor), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpSize.DataBindings?.Add(nameof(lkpSize.EditValue), viewModel, nameof(viewModel.ItemSize), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpOrigin.DataBindings?.Add(nameof(lkpOrigin.DataSource), viewModel, nameof(viewModel.Origins), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpCompany.DataBindings?.Add(nameof(lkpCompany.DataSource), viewModel, nameof(viewModel.Companies), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpOrigin.DataBindings?.Add(nameof(lkpOrigin.EditValue), viewModel, nameof(viewModel.Origin), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpCompany.DataBindings?.Add(nameof(lkpCompany.EditValue), viewModel, nameof(viewModel.Company), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpSize.DataBindings?.Add(nameof(lkpSize.Enabled), tglHasVariant, nameof(tglHasVariant.EditValue), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpColors.DataBindings?.Add(nameof(lkpColors.Enabled), tglHasVariant, nameof(tglHasVariant.EditValue), true, DataSourceUpdateMode.OnPropertyChanged);
            tglHasVariant.DataBindings?.Add(nameof(tglHasVariant.EditValue), viewModel, nameof(viewModel.HasVariant), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            Button_UI.ButtonClick += Button_UI_Click;
            lkpCategory.ButtonClick += LkpCategory_ButtonClick;
            lkpDefaultStore.ButtonClick += LkpDefaultStore_ButtonClick;
            repoLkpUnitName.ButtonClick += RepoLkpUnitName_ButtonClick;
            lkpSize.ButtonClick += LkpSize_ButtonClick;
            lkpColors.ButtonClick += LkpColors_ButtonClick;
            lkpOrigin.ButtonClick += LkpOrigin_ButtonClick;
            lkpCompany.ButtonClick += LkpCompany_ButtonClick;
            repositoryItemButtonEdit1.ButtonClick += RepositoryItemButtonEdit1_Click;
        }

        private void RepositoryItemButtonEdit1_Click(object? sender, EventArgs e)
        {
            Shared.ShowDialog<CustomizePrices>((ItemUnit)gridView1.GetRow(gridView1.FocusedRowHandle), viewModel.PriceNames ?? new System.ComponentModel.BindingList<PriceName>());
            gridControl1.Refresh();
        }

        private void LkpCompany_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {

            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.Company);
            }
        }

        private void LkpOrigin_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {

            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.Origin);
            }
        }

        private void LkpColors_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {

            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.ItemColor);
            }
        }

        private void LkpSize_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {

            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.ItemSize);
            }
        }

        private void RepoLkpUnitName_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                Shared.ShowDialog<AddUnit>();
            }
        }

        private void LkpDefaultStore_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                Shared.ShowDialog<AddStore>();
            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.Store);
            }
        }

        private void LkpCategory_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Plus)
            {
                Shared.ShowDialog<AddCategory>();
            }
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Clear)
            {
                viewModel.Clear(ModifyItemViewModel.Fields.Category);
            }
        }

        private void Button_UI_Click(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            try
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonUI.Update:
                        viewModel.Update();
                        back_action?.Invoke();
                        this.Dispose();
                        Shared.ShowMessage("تم تعديل صنف");
                        break;
                    case (Int16)ButtonUI.Cancel:
                        back_action?.Invoke();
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


        private enum ButtonUI
        {
            Update = 1,
            Cancel = 2,
        }
    }
}

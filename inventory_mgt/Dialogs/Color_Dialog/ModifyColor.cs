using DevExpress.Dialogs.Core.View;
using DevExpress.XtraEditors;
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

namespace inventory_mgt.Dialogs.Color_Dialog
{
    public partial class ModifyColor : DevExpress.XtraEditors.XtraUserControl
    {
        private ModifyColorViewModel viewModel = new ModifyColorViewModel();
        public ModifyColor()
        {
            InitializeComponent();
            InitBinding();
            InitEvent();
        }

        private void InitBinding()
        {
            txtCategoryName.DataBindings.Add(nameof(txtCategoryName.Text), viewModel, nameof(viewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnModify.Click += BtnModify_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            try
            {
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }

        private void BtnModify_Click(object? sender, EventArgs e)
        {
            try
            {
                viewModel.Update();
                Shared.ShowMessage("تم تعديل اللون");
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }
    }
}

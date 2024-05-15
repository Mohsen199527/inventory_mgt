using DevExpress.XtraEditors;
using inventory.core.Application.user_usecase;
using inventory.services;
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

namespace inventory_mgt.Dialogs
{
    public partial class RePasswordDialog : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly RePasswordViewModel viewModel = new RePasswordViewModel();
        public RePasswordDialog()
        {
            InitializeComponent();
            InitBinding();
            InitEventButton();
        }

        private void InitBinding()
        {
            txtCurrentPassword.DataBindings.Add(nameof(txtCurrentPassword.Text), viewModel, nameof(viewModel.CurrentPassword), true, DataSourceUpdateMode.OnPropertyChanged);
            txtNewPassword.DataBindings.Add(nameof(txtNewPassword.Text), viewModel, nameof(viewModel.NewPassword), true, DataSourceUpdateMode.OnPropertyChanged);
            txtReNewPassword.DataBindings.Add(nameof(txtReNewPassword.Text), viewModel, nameof(viewModel.ReNewPassword), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEventButton()
        {
            btnSave.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                    viewModel.Save();
                    Shared.ShowMessage("تم تغير كلمة السر بنجاح");
                    Shared.CloseDialog(this);
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }

            };
            btnCancel.Click += (object? sender, EventArgs e) =>
            {
                Shared.CloseDialog(this);
            };
        }

        private enum ButtonsUI
        {
            Save = 1,
            Cancel = 2,
        }
    }
}

using DevExpress.XtraBars.Docking2010;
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

namespace inventory_mgt.Pages
{
    public partial class CreateUserAccount_Pg : BasedPage
    {
        private CreateUserAccountViewModel viewModel = new CreateUserAccountViewModel();
        public CreateUserAccount_Pg() : base()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitEvent()
        {
            btnCreateUserAccount.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                    viewModel.CreateUserAccount();
                    Shared.ShowMessage("تم انشاء الحساب");
                    Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[0];
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }
            };
        }

        public override void Navigation_Back_ButtonClick(object sender, ButtonEventArgs e)
        {
            base.Navigation_Back_ButtonClick(sender, e);
            Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[0];
        }

        private void InitBinding()
        {
            txtUserName.DataBindings.Add(nameof(txtUserName.Text), viewModel, nameof(viewModel.UserName), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPassword.DataBindings.Add(nameof(txtPassword.Text), viewModel, nameof(viewModel.Password), true, DataSourceUpdateMode.OnPropertyChanged);
            txtRePassword.DataBindings.Add(nameof(txtRePassword.Text), viewModel, nameof(viewModel.RePassword), true, DataSourceUpdateMode.OnPropertyChanged);
        }

       
    }
}

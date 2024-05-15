using DevExpress.CodeParser;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Pages
{
    public partial class Login_pg : BasedPage
    {
        private readonly LoginViewModel viewModel = new LoginViewModel();
        public Login_pg() : base(IsNavigation: false)
        {
            InitializeComponent();
            initEvents();
            initBinding();
        }

        private void initEvents()
        {
            btnLogin.Click += BtnLogin_Click;
            lblCreateAccount.Click += LblCreateAccount_Click;
        }

        private void LblCreateAccount_Click(object? sender, EventArgs e)
        {
            try
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[2];
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }

        private void initBinding()
        {
            txtUserName.DataBindings.Add(nameof(txtUserName.Text), viewModel, nameof(viewModel.UserName), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPassword.DataBindings.Add(nameof(txtPassword.Text), viewModel, nameof(viewModel.Password), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                viewModel.Login();
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }

        }
    }
}

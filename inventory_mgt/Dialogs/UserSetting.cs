namespace inventory_mgt.Dialogs
{
    public partial class UserSetting : DevExpress.XtraEditors.XtraUserControl
    {
        public UserSetting()
        {
            InitializeComponent();
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
        }

        private void Buttons_UI_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            if (e.Button.Properties.Tag != null)
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonsUI.Logout:
                        Application.Restart();
                        break;
                    case (Int16)ButtonsUI.Back:
                        Shared.CloseDialog(this);
                        break;
                    case (Int16)ButtonsUI.RePassword:
                        //new DevExpress.XtraBars.Docking2010.Customization.FlyoutDialog(Shared.Window, new Dialogs.RePasswordDialog()).Show();
                        Shared.ShowDialog<RePasswordDialog>();
                        break;
                    default:
                        break;
                }
                Shared.CloseDialog(this);
            }
        }

        private enum ButtonsUI
        {
            Logout = 1,
            RePassword = 2,
            Back = 3,
        }
    }
}

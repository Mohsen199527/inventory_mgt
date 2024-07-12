using DevExpress.XtraEditors;
using inventory.services;
using inventory_mgt.Dialogs;
using inventory_mgt.Pages;
namespace inventory_mgt
{
    public partial class Main : DevExpress.XtraEditors.XtraForm
    {
        public Main()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            UpdateDataBase();
            InitPages();
            Shared.NavigationFrame = MainNavigation;
            Shared.NavigationFrame.SelectedPage = LoginPage;
            Shared.NavigationPages.Add(LoginPage);
            Shared.NavigationPages.Add(TilesPage);
            Shared.NavigationPages.Add(CreateUserAccountPage);
            Shared.NavigationPages.Add(StorePage);
            Shared.NavigationPages.Add(UnitPage);
            Shared.NavigationPages.Add(CategoryPage);
            Shared.NavigationPages.Add(ItemPage);
            Shared.NavigationPages.Add(ColorPage);
            Shared.NavigationPages.Add(SizePage);
            Shared.NavigationPages.Add(OriginPage);
            Shared.NavigationPages.Add(CompanyPage);
            Shared.NavigationPages.Add(PurchasePage);
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
            //Container<XtraUserControl> uxContainer = new Container<XtraUserControl>();
            ////// var _t = new Item<Login_pg>();
            //uxContainer.Add<Login_pg>(Shared.Life.LongLife);
            //uxContainer.Add<Tiles_pg>(Shared.Life.ShortLife);

            //TilesPage.Controls.Clear();
            //TilesPage.Controls.Add(uxContainer.GetPage<Tiles_pg>());
            //Shared.NavigationFrame.SelectedPage = TilesPage;
            //TilesPage.Controls.Clear();
            //TilesPage.Controls.Add(uxContainer.GetPage<Tiles_pg>());
            //Shared.NavigationFrame.SelectedPage = TilesPage;

            //TilesPage.Controls.Clear();
            //TilesPage.Controls.Add(uxContainer.GetPage<Login_pg>());
            //uxContainer.GetPage<Login_pg>();
            //Shared.NavigationFrame.SelectedPage = TilesPage;

            //TilesPage.Controls.Clear();
            //TilesPage.Controls.Add(uxContainer.GetPage<Login_pg>());
            //Shared.NavigationFrame.SelectedPage = TilesPage;
        }

        private void Buttons_UI_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            try
            {
                Shared.IsLogin();
                if (e.Button.Properties.Tag != null)
                {
                    switch ((Int16)e.Button.Properties.Tag)
                    {
                        case (Int16)ButtonsUI.UserSettings:
                            Shared.ShowDialog<UserSetting>();
                            break;
                        case (Int16)ButtonsUI.Settings:

                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }

        }

        private void InitPages()
        {
            LoginPage.Controls.Add(PageBuilder<Login_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            TilesPage.Controls.Add(PageBuilder<Tiles_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            CreateUserAccountPage.Controls.Add(PageBuilder<CreateUserAccount_Pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());
            StorePage.Controls.Add(PageBuilder<Stores_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            UnitPage.Controls.Add(PageBuilder<Units_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            CategoryPage.Controls.Add(PageBuilder<Categories_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            ItemPage.Controls.Add(PageBuilder<Items_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            ColorPage.Controls.Add(PageBuilder<Colors_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            SizePage.Controls.Add(PageBuilder<Sizes_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            OriginPage.Controls.Add(PageBuilder<Origins_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            CompanyPage.Controls.Add(PageBuilder<Companies_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());

            PurchasePage.Controls.Add(PageBuilder<Purchases_pg>.
                GetPageBuilder().
                Docking(DockStyle.Fill).
                BuildPage());
        }

        private async void UpdateDataBase()
        {
            await new AppDBContext().Migrate();
        }

        private enum ButtonsUI
        {
            UserSettings = 1,
            Settings = 2,
        }
    }
}
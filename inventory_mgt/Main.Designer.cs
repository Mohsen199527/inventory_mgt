namespace inventory_mgt
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions3 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions4 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            Buttons_UI = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            MainNavigation = new DevExpress.XtraBars.Navigation.NavigationFrame();
            LoginPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            ColorPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            ItemPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            TilesPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            CreateUserAccountPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            StorePage = new DevExpress.XtraBars.Navigation.NavigationPage();
            UnitPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            CategoryPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            SizePage = new DevExpress.XtraBars.Navigation.NavigationPage();
            OriginPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            CompanyPage = new DevExpress.XtraBars.Navigation.NavigationPage();
            PurchasePage = new DevExpress.XtraBars.Navigation.NavigationPage();
            ((System.ComponentModel.ISupportInitialize)MainNavigation).BeginInit();
            MainNavigation.SuspendLayout();
            SuspendLayout();
            // 
            // Buttons_UI
            // 
            windowsuiButtonImageOptions3.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions3.SvgImage");
            windowsuiButtonImageOptions4.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions4.SvgImage");
            Buttons_UI.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("مستخدم", true, windowsuiButtonImageOptions3, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)1, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton("اعدادات", true, windowsuiButtonImageOptions4, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)2, -1, false) });
            Buttons_UI.ContentAlignment = ContentAlignment.MiddleLeft;
            Buttons_UI.Dock = DockStyle.Top;
            Buttons_UI.Location = new Point(0, 0);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(19);
            Buttons_UI.Size = new Size(742, 77);
            Buttons_UI.TabIndex = 1;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // MainNavigation
            // 
            MainNavigation.Controls.Add(LoginPage);
            MainNavigation.Controls.Add(ColorPage);
            MainNavigation.Controls.Add(ItemPage);
            MainNavigation.Controls.Add(TilesPage);
            MainNavigation.Controls.Add(CreateUserAccountPage);
            MainNavigation.Controls.Add(StorePage);
            MainNavigation.Controls.Add(UnitPage);
            MainNavigation.Controls.Add(CategoryPage);
            MainNavigation.Controls.Add(SizePage);
            MainNavigation.Controls.Add(OriginPage);
            MainNavigation.Controls.Add(CompanyPage);
            MainNavigation.Controls.Add(PurchasePage);
            MainNavigation.Dock = DockStyle.Fill;
            MainNavigation.Location = new Point(0, 77);
            MainNavigation.Name = "MainNavigation";
            MainNavigation.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] { LoginPage, TilesPage, CreateUserAccountPage, StorePage, UnitPage, CategoryPage, ItemPage, ColorPage, SizePage, OriginPage, CompanyPage, PurchasePage });
            MainNavigation.SelectedPage = LoginPage;
            MainNavigation.Size = new Size(742, 317);
            MainNavigation.TabIndex = 2;
            MainNavigation.Text = "MainNavigation";
            // 
            // LoginPage
            // 
            LoginPage.Caption = "LoginPage";
            LoginPage.Name = "LoginPage";
            LoginPage.Size = new Size(742, 317);
            // 
            // ColorPage
            // 
            ColorPage.Caption = "ColorPage";
            ColorPage.Name = "ColorPage";
            ColorPage.Size = new Size(742, 317);
            // 
            // ItemPage
            // 
            ItemPage.Caption = "ItemPage";
            ItemPage.Name = "ItemPage";
            ItemPage.Size = new Size(742, 317);
            // 
            // TilesPage
            // 
            TilesPage.Caption = "TilesPage";
            TilesPage.Name = "TilesPage";
            TilesPage.Size = new Size(742, 317);
            // 
            // CreateUserAccountPage
            // 
            CreateUserAccountPage.Caption = "CreateUserAccountPage";
            CreateUserAccountPage.Name = "CreateUserAccountPage";
            CreateUserAccountPage.Size = new Size(742, 317);
            // 
            // StorePage
            // 
            StorePage.Caption = "StorePage";
            StorePage.Name = "StorePage";
            StorePage.Size = new Size(742, 317);
            // 
            // UnitPage
            // 
            UnitPage.Caption = "UnitPage";
            UnitPage.Name = "UnitPage";
            UnitPage.Size = new Size(742, 317);
            // 
            // CategoryPage
            // 
            CategoryPage.Caption = "CategoryPage";
            CategoryPage.Name = "CategoryPage";
            CategoryPage.Size = new Size(742, 317);
            // 
            // SizePage
            // 
            SizePage.Caption = "SizePage";
            SizePage.Name = "SizePage";
            SizePage.Size = new Size(742, 317);
            // 
            // OriginPage
            // 
            OriginPage.Caption = "OriginPage";
            OriginPage.Name = "OriginPage";
            OriginPage.Size = new Size(742, 317);
            // 
            // CompanyPage
            // 
            CompanyPage.Caption = "CompanyPage";
            CompanyPage.Name = "CompanyPage";
            CompanyPage.Size = new Size(742, 317);
            // 
            // PurchasePage
            // 
            PurchasePage.Name = "PurchasePage";
            PurchasePage.Size = new Size(742, 317);
            // 
            // Main
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(742, 394);
            Controls.Add(MainNavigation);
            Controls.Add(Buttons_UI);
            Font = new Font("Tahoma", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "Main";
            Text = "Ansari Inventory";
            ((System.ComponentModel.ISupportInitialize)MainNavigation).EndInit();
            MainNavigation.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
        private DevExpress.XtraBars.Navigation.NavigationFrame MainNavigation;
        private DevExpress.XtraBars.Navigation.NavigationPage LoginPage;
        private DevExpress.XtraBars.Navigation.NavigationPage TilesPage;
        private DevExpress.XtraBars.Navigation.NavigationPage CreateUserAccountPage;
        private DevExpress.XtraBars.Navigation.NavigationPage StorePage;
        private DevExpress.XtraBars.Navigation.NavigationPage UnitPage;
        private DevExpress.XtraBars.Navigation.NavigationPage CategoryPage;
        private DevExpress.XtraBars.Navigation.NavigationPage ItemPage;
        private DevExpress.XtraBars.Navigation.NavigationPage ColorPage;
        private DevExpress.XtraBars.Navigation.NavigationPage SizePage;
        private DevExpress.XtraBars.Navigation.NavigationPage OriginPage;
        private DevExpress.XtraBars.Navigation.NavigationPage CompanyPage;
        private DevExpress.XtraBars.Navigation.NavigationPage PurchasePage;
    }
}
namespace inventory_mgt.Pages
{
    partial class Login_pg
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login_pg));
            btnLogin = new DevExpress.XtraEditors.SimpleButton();
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            lblCreateAccount = new DevExpress.XtraEditors.LabelControl();
            txtPassword = new DevExpress.XtraEditors.TextEdit();
            txtUserName = new DevExpress.XtraEditors.TextEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUserName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Appearance.BackColor = Color.DodgerBlue;
            btnLogin.Appearance.Options.UseBackColor = true;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Location = new Point(280, 504);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.MaximumSize = new Size(300, 62);
            btnLogin.MinimumSize = new Size(120, 54);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 62);
            btnLogin.StyleController = layoutControl1;
            btnLogin.TabIndex = 3;
            btnLogin.Text = "تسجيل الدخول";
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(lblCreateAccount);
            layoutControl1.Controls.Add(txtPassword);
            layoutControl1.Controls.Add(btnLogin);
            layoutControl1.Controls.Add(txtUserName);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 82);
            layoutControl1.Margin = new Padding(4, 5, 4, 5);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(861, 743);
            layoutControl1.TabIndex = 4;
            layoutControl1.Text = "layoutControl1";
            // 
            // lblCreateAccount
            // 
            lblCreateAccount.Appearance.ForeColor = Color.White;
            lblCreateAccount.Appearance.Options.UseForeColor = true;
            lblCreateAccount.AppearanceHovered.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point);
            lblCreateAccount.AppearanceHovered.Options.UseFont = true;
            lblCreateAccount.Cursor = Cursors.Hand;
            lblCreateAccount.Location = new Point(377, 595);
            lblCreateAccount.Name = "lblCreateAccount";
            lblCreateAccount.Padding = new Padding(20, 9, 10, 9);
            lblCreateAccount.Size = new Size(106, 38);
            lblCreateAccount.StyleController = layoutControl1;
            lblCreateAccount.TabIndex = 4;
            lblCreateAccount.Text = "انشاء حساب";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(17, 380);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.False;
            txtPassword.Properties.Appearance.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtPassword.Properties.Appearance.Options.UseFont = true;
            txtPassword.Properties.Appearance.Options.UseTextOptions = true;
            txtPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtPassword.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            txtPassword.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far;
            txtPassword.Properties.ContextImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.False;
            txtPassword.Properties.ContextImageOptions.Image = (Image)resources.GetObject("txtPassword.Properties.ContextImageOptions.Image");
            txtPassword.Properties.ContextImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
            txtPassword.Properties.NullText = "كلمة السر";
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(827, 76);
            txtPassword.StyleController = layoutControl1;
            txtPassword.TabIndex = 2;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(17, 278);
            txtUserName.Margin = new Padding(4, 5, 4, 5);
            txtUserName.MinimumSize = new Size(825, 0);
            txtUserName.Name = "txtUserName";
            txtUserName.Properties.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.False;
            txtUserName.Properties.Appearance.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtUserName.Properties.Appearance.Options.UseFont = true;
            txtUserName.Properties.Appearance.Options.UseTextOptions = true;
            txtUserName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtUserName.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            txtUserName.Properties.ContextImageOptions.Alignment = DevExpress.XtraEditors.ContextImageAlignment.Far;
            txtUserName.Properties.ContextImageOptions.AllowChangeAnimation = DevExpress.Utils.DefaultBoolean.True;
            txtUserName.Properties.ContextImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.False;
            txtUserName.Properties.ContextImageOptions.Image = (Image)resources.GetObject("txtUserName.Properties.ContextImageOptions.Image");
            txtUserName.Properties.NullText = "اسم المستخدم";
            txtUserName.Size = new Size(827, 76);
            txtUserName.StyleController = layoutControl1;
            txtUserName.TabIndex = 0;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem3, emptySpaceItem1, emptySpaceItem2, layoutControlItem2, layoutControlItem1, layoutControlItem4 });
            Root.Name = "Root";
            Root.Size = new Size(861, 743);
            Root.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem3.ContentVertAlignment = DevExpress.Utils.VertAlignment.Top;
            layoutControlItem3.Control = txtPassword;
            layoutControlItem3.Location = new Point(0, 368);
            layoutControlItem3.MaxSize = new Size(831, 100);
            layoutControlItem3.MinSize = new Size(831, 100);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(841, 100);
            layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem3.TextSize = new Size(0, 0);
            layoutControlItem3.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 0);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(841, 266);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.AllowHotTrack = false;
            emptySpaceItem2.Location = new Point(0, 625);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(841, 98);
            emptySpaceItem2.TextSize = new Size(0, 0);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem2.ContentVertAlignment = DevExpress.Utils.VertAlignment.Center;
            layoutControlItem2.Control = btnLogin;
            layoutControlItem2.Location = new Point(0, 468);
            layoutControlItem2.MaxSize = new Size(831, 115);
            layoutControlItem2.MinSize = new Size(831, 115);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(841, 115);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem1.Control = txtUserName;
            layoutControlItem1.Location = new Point(0, 266);
            layoutControlItem1.MaxSize = new Size(831, 102);
            layoutControlItem1.MinSize = new Size(831, 102);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(841, 102);
            layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem1.TextSize = new Size(0, 0);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem4.Control = lblCreateAccount;
            layoutControlItem4.Location = new Point(0, 583);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(841, 42);
            layoutControlItem4.Text = "انشاء حساب";
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // Login_pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Name = "Login_pg";
            Size = new Size(861, 825);
            Controls.SetChildIndex(layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUserName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnLogin;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.TextEdit txtUserName;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraEditors.LabelControl lblCreateAccount;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
    }
}

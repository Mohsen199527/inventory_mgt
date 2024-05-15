namespace inventory_mgt.Pages
{
    partial class CreateUserAccount_Pg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateUserAccount_Pg));
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            btnCreateUserAccount = new DevExpress.XtraEditors.SimpleButton();
            txtUserName = new DevExpress.XtraEditors.TextEdit();
            txtPassword = new DevExpress.XtraEditors.TextEdit();
            txtRePassword = new DevExpress.XtraEditors.TextEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtUserName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRePassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnCreateUserAccount);
            layoutControl1.Controls.Add(txtUserName);
            layoutControl1.Controls.Add(txtPassword);
            layoutControl1.Controls.Add(txtRePassword);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 82);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(861, 743);
            layoutControl1.TabIndex = 4;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnCreateUserAccount
            // 
            btnCreateUserAccount.Appearance.BackColor = Color.DodgerBlue;
            btnCreateUserAccount.Appearance.Options.UseBackColor = true;
            btnCreateUserAccount.Cursor = Cursors.Hand;
            btnCreateUserAccount.Location = new Point(280, 536);
            btnCreateUserAccount.MaximumSize = new Size(300, 62);
            btnCreateUserAccount.Name = "btnCreateUserAccount";
            btnCreateUserAccount.Size = new Size(300, 62);
            btnCreateUserAccount.StyleController = layoutControl1;
            btnCreateUserAccount.TabIndex = 5;
            btnCreateUserAccount.Text = "انشاء حساب";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(17, 212);
            txtUserName.Name = "txtUserName";
            txtUserName.Properties.Appearance.Options.UseTextOptions = true;
            txtUserName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtUserName.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            txtUserName.Properties.ContextImageOptions.Image = (Image)resources.GetObject("textEdit1.Properties.ContextImageOptions.Image");
            txtUserName.Size = new Size(827, 76);
            txtUserName.StyleController = layoutControl1;
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(17, 312);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.Appearance.Options.UseTextOptions = true;
            txtPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtPassword.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            txtPassword.Properties.ContextImageOptions.Image = (Image)resources.GetObject("textEdit2.Properties.ContextImageOptions.Image");
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(827, 76);
            txtPassword.StyleController = layoutControl1;
            txtPassword.TabIndex = 2;
            // 
            // txtRePassword
            // 
            txtRePassword.Location = new Point(17, 410);
            txtRePassword.Name = "txtRePassword";
            txtRePassword.Properties.Appearance.Options.UseTextOptions = true;
            txtRePassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtRePassword.Properties.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            txtRePassword.Properties.ContextImageOptions.Image = (Image)resources.GetObject("textEdit3.Properties.ContextImageOptions.Image");
            txtRePassword.Properties.UseSystemPasswordChar = true;
            txtRePassword.Size = new Size(827, 76);
            txtRePassword.StyleController = layoutControl1;
            txtRePassword.TabIndex = 3;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, layoutControlItem3, layoutControlItem4, emptySpaceItem1, emptySpaceItem3 });
            Root.Name = "Root";
            Root.Size = new Size(861, 743);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem1.Control = txtUserName;
            layoutControlItem1.Location = new Point(0, 200);
            layoutControlItem1.MaxSize = new Size(831, 102);
            layoutControlItem1.MinSize = new Size(114, 80);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(841, 100);
            layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem1.TextSize = new Size(0, 0);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem2.Control = txtPassword;
            layoutControlItem2.Location = new Point(0, 300);
            layoutControlItem2.MaxSize = new Size(831, 102);
            layoutControlItem2.MinSize = new Size(114, 80);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(841, 98);
            layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem3.Control = txtRePassword;
            layoutControlItem3.Location = new Point(0, 398);
            layoutControlItem3.MaxSize = new Size(831, 102);
            layoutControlItem3.MinSize = new Size(114, 80);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(841, 102);
            layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem3.TextSize = new Size(0, 0);
            layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.ContentHorzAlignment = DevExpress.Utils.HorzAlignment.Center;
            layoutControlItem4.ContentVertAlignment = DevExpress.Utils.VertAlignment.Center;
            layoutControlItem4.Control = btnCreateUserAccount;
            layoutControlItem4.Location = new Point(0, 500);
            layoutControlItem4.MaxSize = new Size(831, 115);
            layoutControlItem4.MinSize = new Size(831, 115);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Padding = new DevExpress.XtraLayout.Utils.Padding(10, 10, 10, 10);
            layoutControlItem4.Size = new Size(841, 115);
            layoutControlItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 615);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(841, 108);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.AllowHotTrack = false;
            emptySpaceItem3.Location = new Point(0, 0);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(841, 200);
            emptySpaceItem3.TextSize = new Size(0, 0);
            // 
            // CreateUserAccount_Pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Name = "CreateUserAccount_Pg";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(861, 825);
            Controls.SetChildIndex(layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtUserName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRePassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.SimpleButton btnCreateUserAccount;
        private DevExpress.XtraEditors.TextEdit txtUserName;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.TextEdit txtRePassword;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
    }
}

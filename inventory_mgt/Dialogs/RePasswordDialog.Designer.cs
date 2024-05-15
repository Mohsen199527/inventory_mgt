namespace inventory_mgt.Dialogs
{
    partial class RePasswordDialog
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
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            txtCurrentPassword = new DevExpress.XtraEditors.TextEdit();
            txtNewPassword = new DevExpress.XtraEditors.TextEdit();
            txtReNewPassword = new DevExpress.XtraEditors.TextEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtCurrentPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtNewPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtReNewPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem5).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnCancel);
            layoutControl1.Controls.Add(txtCurrentPassword);
            layoutControl1.Controls.Add(txtNewPassword);
            layoutControl1.Controls.Add(txtReNewPassword);
            layoutControl1.Controls.Add(btnSave);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(728, 432);
            layoutControl1.TabIndex = 0;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnCancel
            // 
            btnCancel.Appearance.BackColor = Color.DodgerBlue;
            btnCancel.Appearance.Options.UseBackColor = true;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(149, 334);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(93, 62);
            btnCancel.StyleController = layoutControl1;
            btnCancel.TabIndex = 4;
            btnCancel.Text = "الغاء";
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.Location = new Point(12, 135);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.Properties.Appearance.Options.UseTextOptions = true;
            txtCurrentPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtCurrentPassword.Properties.UseSystemPasswordChar = true;
            txtCurrentPassword.Size = new Size(510, 50);
            txtCurrentPassword.StyleController = layoutControl1;
            txtCurrentPassword.TabIndex = 0;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(12, 226);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Properties.Appearance.Options.UseTextOptions = true;
            txtNewPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtNewPassword.Properties.UseSystemPasswordChar = true;
            txtNewPassword.Size = new Size(510, 50);
            txtNewPassword.StyleController = layoutControl1;
            txtNewPassword.TabIndex = 2;
            // 
            // txtReNewPassword
            // 
            txtReNewPassword.Location = new Point(12, 280);
            txtReNewPassword.Name = "txtReNewPassword";
            txtReNewPassword.Properties.Appearance.Options.UseTextOptions = true;
            txtReNewPassword.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            txtReNewPassword.Properties.UseSystemPasswordChar = true;
            txtReNewPassword.Size = new Size(510, 50);
            txtReNewPassword.StyleController = layoutControl1;
            txtReNewPassword.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Appearance.BackColor = Color.DodgerBlue;
            btnSave.Appearance.Options.UseBackColor = true;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Location = new Point(12, 334);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(123, 62);
            btnSave.StyleController = layoutControl1;
            btnSave.TabIndex = 5;
            btnSave.Text = "حفظ";
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { emptySpaceItem1, emptySpaceItem2, emptySpaceItem3, layoutControlItem1, layoutControlItem2, layoutControlItem3, layoutControlItem4, emptySpaceItem4, layoutControlItem5, emptySpaceItem5 });
            Root.Name = "Root";
            Root.Size = new Size(728, 432);
            Root.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 388);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(708, 24);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.AllowHotTrack = false;
            emptySpaceItem2.Location = new Point(0, 0);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(708, 123);
            emptySpaceItem2.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            emptySpaceItem3.AllowHotTrack = false;
            emptySpaceItem3.Location = new Point(0, 177);
            emptySpaceItem3.Name = "emptySpaceItem3";
            emptySpaceItem3.Size = new Size(708, 37);
            emptySpaceItem3.TextSize = new Size(0, 0);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = txtCurrentPassword;
            layoutControlItem1.Location = new Point(0, 123);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(708, 54);
            layoutControlItem1.Text = "كلمة السر الحالية";
            layoutControlItem1.TextSize = new Size(182, 20);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = txtNewPassword;
            layoutControlItem2.Location = new Point(0, 214);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(708, 54);
            layoutControlItem2.Text = "كلمة السر الجديدة";
            layoutControlItem2.TextSize = new Size(182, 20);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = txtReNewPassword;
            layoutControlItem3.Location = new Point(0, 268);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(708, 54);
            layoutControlItem3.Text = "اعادة تأكيد كلمة السر الجديدة";
            layoutControlItem3.TextSize = new Size(182, 20);
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = btnSave;
            layoutControlItem4.Location = new Point(0, 322);
            layoutControlItem4.MaxSize = new Size(127, 66);
            layoutControlItem4.MinSize = new Size(127, 66);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(127, 66);
            layoutControlItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // emptySpaceItem4
            // 
            emptySpaceItem4.AllowHotTrack = false;
            emptySpaceItem4.Location = new Point(234, 322);
            emptySpaceItem4.Name = "emptySpaceItem4";
            emptySpaceItem4.Size = new Size(474, 66);
            emptySpaceItem4.TextSize = new Size(0, 0);
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.Control = btnCancel;
            layoutControlItem5.Location = new Point(137, 322);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new Size(97, 66);
            layoutControlItem5.TextSize = new Size(0, 0);
            layoutControlItem5.TextVisible = false;
            // 
            // emptySpaceItem5
            // 
            emptySpaceItem5.AllowHotTrack = false;
            emptySpaceItem5.Location = new Point(127, 322);
            emptySpaceItem5.MaxSize = new Size(10, 66);
            emptySpaceItem5.MinSize = new Size(10, 66);
            emptySpaceItem5.Name = "emptySpaceItem5";
            emptySpaceItem5.Size = new Size(10, 66);
            emptySpaceItem5.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem5.TextSize = new Size(0, 0);
            // 
            // RePasswordDialog
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Name = "RePasswordDialog";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(728, 432);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtCurrentPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtNewPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtReNewPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.TextEdit txtCurrentPassword;
        private DevExpress.XtraEditors.TextEdit txtNewPassword;
        private DevExpress.XtraEditors.TextEdit txtReNewPassword;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
    }
}

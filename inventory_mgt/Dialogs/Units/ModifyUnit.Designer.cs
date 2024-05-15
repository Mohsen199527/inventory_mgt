namespace inventory_mgt.Dialogs.Units
{
    partial class ModifyUnit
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
            btnModify = new DevExpress.XtraEditors.SimpleButton();
            tglIsVisable = new DevExpress.XtraEditors.ToggleSwitch();
            txtUnitName = new DevExpress.XtraEditors.TextEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tglIsVisable.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUnitName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem6).BeginInit();
            SuspendLayout();
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnCancel);
            layoutControl1.Controls.Add(btnModify);
            layoutControl1.Controls.Add(tglIsVisable);
            layoutControl1.Controls.Add(txtUnitName);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(620, 382);
            layoutControl1.TabIndex = 1;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnCancel
            // 
            btnCancel.Appearance.BackColor = Color.DodgerBlue;
            btnCancel.Appearance.Options.UseBackColor = true;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(169, 262);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(101, 62);
            btnCancel.StyleController = layoutControl1;
            btnCancel.TabIndex = 3;
            btnCancel.Text = "الغاء";
            // 
            // btnModify
            // 
            btnModify.Appearance.BackColor = Color.DodgerBlue;
            btnModify.Appearance.Options.UseBackColor = true;
            btnModify.Cursor = Cursors.Hand;
            btnModify.Location = new Point(12, 262);
            btnModify.Name = "btnModify";
            btnModify.Size = new Size(138, 62);
            btnModify.StyleController = layoutControl1;
            btnModify.TabIndex = 4;
            btnModify.Text = "تعديل";
            // 
            // tglIsVisable
            // 
            tglIsVisable.Location = new Point(12, 206);
            tglIsVisable.Name = "tglIsVisable";
            tglIsVisable.Properties.OffText = "عدم الاظهار";
            tglIsVisable.Properties.OnText = "اظهار";
            tglIsVisable.Size = new Size(596, 52);
            tglIsVisable.StyleController = layoutControl1;
            tglIsVisable.TabIndex = 2;
            // 
            // txtUnitName
            // 
            txtUnitName.Location = new Point(12, 152);
            txtUnitName.Name = "txtUnitName";
            txtUnitName.Size = new Size(512, 50);
            txtUnitName.StyleController = layoutControl1;
            txtUnitName.TabIndex = 0;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { emptySpaceItem1, layoutControlItem1, layoutControlItem2, emptySpaceItem2, layoutControlItem3, layoutControlItem4, emptySpaceItem5, emptySpaceItem6 });
            Root.Name = "Root";
            Root.Size = new Size(620, 382);
            Root.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(0, 316);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(600, 46);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = txtUnitName;
            layoutControlItem1.Location = new Point(0, 140);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(600, 54);
            layoutControlItem1.Text = "اسم الوحدة";
            layoutControlItem1.TextSize = new Size(72, 20);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = tglIsVisable;
            layoutControlItem2.Location = new Point(0, 194);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(600, 56);
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.AllowHotTrack = false;
            emptySpaceItem2.Location = new Point(0, 0);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(600, 140);
            emptySpaceItem2.TextSize = new Size(0, 0);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.Control = btnModify;
            layoutControlItem3.Location = new Point(0, 250);
            layoutControlItem3.MaxSize = new Size(142, 66);
            layoutControlItem3.MinSize = new Size(142, 66);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(142, 66);
            layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem3.TextSize = new Size(0, 0);
            layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.Control = btnCancel;
            layoutControlItem4.Location = new Point(157, 250);
            layoutControlItem4.MaxSize = new Size(105, 66);
            layoutControlItem4.MinSize = new Size(105, 66);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(105, 66);
            layoutControlItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem4.TextSize = new Size(0, 0);
            layoutControlItem4.TextVisible = false;
            // 
            // emptySpaceItem5
            // 
            emptySpaceItem5.AllowHotTrack = false;
            emptySpaceItem5.Location = new Point(262, 250);
            emptySpaceItem5.Name = "emptySpaceItem5";
            emptySpaceItem5.Size = new Size(338, 66);
            emptySpaceItem5.TextSize = new Size(0, 0);
            // 
            // emptySpaceItem6
            // 
            emptySpaceItem6.AllowHotTrack = false;
            emptySpaceItem6.Location = new Point(142, 250);
            emptySpaceItem6.MaxSize = new Size(15, 66);
            emptySpaceItem6.MinSize = new Size(15, 66);
            emptySpaceItem6.Name = "emptySpaceItem6";
            emptySpaceItem6.Size = new Size(15, 66);
            emptySpaceItem6.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            emptySpaceItem6.TextSize = new Size(0, 0);
            // 
            // ModifyUnit
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Name = "ModifyUnit";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(620, 382);
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tglIsVisable.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUnitName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem5).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem6).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnModify;
        private DevExpress.XtraEditors.ToggleSwitch tglIsVisable;
        private DevExpress.XtraEditors.TextEdit txtUnitName;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem6;
    }
}

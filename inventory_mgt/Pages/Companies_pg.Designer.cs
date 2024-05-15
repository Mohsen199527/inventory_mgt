namespace inventory_mgt.Pages
{
    partial class Companies_pg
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
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions1 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Companies_pg));
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions2 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            Buttons_UI = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            searchControl2 = new DevExpress.XtraEditors.SearchControl();
            searchControl1 = new DevExpress.XtraEditors.SearchControl();
            searchControl3 = new DevExpress.XtraEditors.SearchControl();
            gcCompanies = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cName = new DevExpress.XtraGrid.Columns.GridColumn();
            cCate = new DevExpress.XtraGrid.Columns.GridColumn();
            Buttons_UI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)searchControl2.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)searchControl3.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gcCompanies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // Buttons_UI
            // 
            windowsuiButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions1.SvgImage");
            windowsuiButtonImageOptions2.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions2.SvgImage");
            Buttons_UI.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("اضافة", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)1, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton("تعديل", true, windowsuiButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)2, -1, false) });
            Buttons_UI.Controls.Add(searchControl3);
            Buttons_UI.Controls.Add(searchControl2);
            Buttons_UI.Controls.Add(searchControl1);
            Buttons_UI.Dock = DockStyle.Bottom;
            Buttons_UI.Location = new Point(0, 401);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(28, 29, 28, 29);
            Buttons_UI.Size = new Size(682, 82);
            Buttons_UI.TabIndex = 10;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // searchControl2
            // 
            searchControl2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl2.Location = new Point(1102, 12);
            searchControl2.MaximumSize = new Size(649, 49);
            searchControl2.MinimumSize = new Size(184, 49);
            searchControl2.Name = "searchControl2";
            searchControl2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton(), new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl2.Properties.FindDelay = 2000;
            searchControl2.Properties.PopupSizeable = true;
            searchControl2.Properties.ShowClearButton = false;
            searchControl2.Properties.ShowSearchButton = false;
            searchControl2.Size = new Size(250, 49);
            searchControl2.TabIndex = 2;
            // 
            // searchControl1
            // 
            searchControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl1.Location = new Point(1757, 14);
            searchControl1.MaximumSize = new Size(649, 49);
            searchControl1.MinimumSize = new Size(184, 49);
            searchControl1.Name = "searchControl1";
            searchControl1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton(), new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton(), new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl1.Properties.FindDelay = 2000;
            searchControl1.Properties.PopupSizeable = true;
            searchControl1.Properties.ShowClearButton = false;
            searchControl1.Properties.ShowSearchButton = false;
            searchControl1.Size = new Size(250, 49);
            searchControl1.TabIndex = 0;
            // 
            // searchControl3
            // 
            searchControl3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl3.Client = gcCompanies;
            searchControl3.Location = new Point(423, 11);
            searchControl3.MaximumSize = new Size(649, 49);
            searchControl3.MinimumSize = new Size(184, 49);
            searchControl3.Name = "searchControl3";
            searchControl3.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl3.Properties.Client = gcCompanies;
            searchControl3.Properties.FindDelay = 2000;
            searchControl3.Properties.PopupSizeable = true;
            searchControl3.Properties.ShowClearButton = false;
            searchControl3.Properties.ShowSearchButton = false;
            searchControl3.Size = new Size(250, 49);
            searchControl3.TabIndex = 3;
            // 
            // gcCompanies
            // 
            gcCompanies.Dock = DockStyle.Fill;
            gcCompanies.Location = new Point(0, 82);
            gcCompanies.MainView = gridView1;
            gcCompanies.Name = "gcCompanies";
            gcCompanies.Size = new Size(682, 319);
            gcCompanies.TabIndex = 12;
            gcCompanies.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cName, cCate });
            gridView1.DetailHeight = 349;
            gridView1.GridControl = gcCompanies;
            gridView1.Name = "gridView1";
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowIndicator = false;
            // 
            // cID
            // 
            cID.Caption = "ID";
            cID.FieldName = "ID";
            cID.MinWidth = 19;
            cID.Name = "cID";
            cID.OptionsColumn.AllowEdit = false;
            // 
            // cName
            // 
            cName.Caption = "الشركات";
            cName.FieldName = "Name";
            cName.MinWidth = 19;
            cName.Name = "cName";
            cName.OptionsColumn.AllowEdit = false;
            cName.Visible = true;
            cName.VisibleIndex = 0;
            // 
            // cCate
            // 
            cCate.Caption = "vis";
            cCate.FieldName = "Name";
            cCate.MinWidth = 19;
            cCate.Name = "cCate";
            cCate.OptionsColumn.AllowEdit = false;
            // 
            // Companies_pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gcCompanies);
            Controls.Add(Buttons_UI);
            Name = "Companies_pg";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(682, 483);
            Controls.SetChildIndex(Buttons_UI, 0);
            Controls.SetChildIndex(gcCompanies, 0);
            Buttons_UI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)searchControl2.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)searchControl3.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gcCompanies).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
        private DevExpress.XtraEditors.SearchControl searchControl2;
        private DevExpress.XtraEditors.SearchControl searchControl1;
        private DevExpress.XtraEditors.SearchControl searchControl3;
        private DevExpress.XtraGrid.GridControl gcCompanies;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cName;
        private DevExpress.XtraGrid.Columns.GridColumn cCate;
    }
}

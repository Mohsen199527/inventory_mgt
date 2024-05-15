namespace inventory_mgt.Pages
{
    partial class Purchases_pg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Purchases_pg));
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions2 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            searchControl1 = new DevExpress.XtraEditors.SearchControl();
            Buttons_UI = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            gcPurchases = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cName = new DevExpress.XtraGrid.Columns.GridColumn();
            cSKU = new DevExpress.XtraGrid.Columns.GridColumn();
            cCate = new DevExpress.XtraGrid.Columns.GridColumn();
            cDefaultStore = new DevExpress.XtraGrid.Columns.GridColumn();
            cCompany = new DevExpress.XtraGrid.Columns.GridColumn();
            cOrigin = new DevExpress.XtraGrid.Columns.GridColumn();
            cColor = new DevExpress.XtraGrid.Columns.GridColumn();
            cSize = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).BeginInit();
            Buttons_UI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcPurchases).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // searchControl1
            // 
            searchControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl1.Client = gcPurchases;
            searchControl1.Location = new Point(419, 13);
            searchControl1.MaximumSize = new Size(649, 49);
            searchControl1.MinimumSize = new Size(184, 49);
            searchControl1.Name = "searchControl1";
            searchControl1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl1.Properties.Client = gcPurchases;
            searchControl1.Properties.FindDelay = 2000;
            searchControl1.Properties.PopupSizeable = true;
            searchControl1.Properties.ShowClearButton = false;
            searchControl1.Properties.ShowSearchButton = false;
            searchControl1.Size = new Size(250, 49);
            searchControl1.TabIndex = 4;
            // 
            // Buttons_UI
            // 
            windowsuiButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions1.SvgImage");
            windowsuiButtonImageOptions2.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions2.SvgImage");
            Buttons_UI.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("اضافة", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)1, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton("تعديل", true, windowsuiButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)2, -1, false) });
            Buttons_UI.Controls.Add(searchControl1);
            Buttons_UI.Dock = DockStyle.Bottom;
            Buttons_UI.Location = new Point(0, 401);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(28, 29, 28, 29);
            Buttons_UI.Size = new Size(680, 82);
            Buttons_UI.TabIndex = 15;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // gcPurchases
            // 
            gcPurchases.Dock = DockStyle.Fill;
            gcPurchases.Location = new Point(0, 82);
            gcPurchases.MainView = gridView1;
            gcPurchases.Name = "gcPurchases";
            gcPurchases.Size = new Size(680, 319);
            gcPurchases.TabIndex = 16;
            gcPurchases.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cName, cSKU, cCate, cDefaultStore, cCompany, cOrigin, cColor, cSize });
            gridView1.DetailHeight = 349;
            gridView1.GridControl = gcPurchases;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.AllowGroupExpandAnimation = DevExpress.Utils.DefaultBoolean.True;
            gridView1.OptionsBehavior.AllowSortAnimation = DevExpress.Utils.DefaultBoolean.True;
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsImageLoad.AnimationType = DevExpress.Utils.ImageContentAnimationType.Push;
            gridView1.OptionsView.AnimationType = DevExpress.XtraGrid.Views.Base.GridAnimationType.AnimateAllContent;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowIndicator = false;
            gridView1.OptionsView.WaitAnimationOptions = DevExpress.XtraEditors.WaitAnimationOptions.Indicator;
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
            cName.Caption = "اسم الصنف";
            cName.FieldName = "Name";
            cName.MinWidth = 19;
            cName.Name = "cName";
            cName.OptionsColumn.AllowEdit = false;
            cName.Visible = true;
            cName.VisibleIndex = 0;
            // 
            // cSKU
            // 
            cSKU.Caption = "رمز الصنف";
            cSKU.FieldName = "SKU";
            cSKU.MinWidth = 19;
            cSKU.Name = "cSKU";
            cSKU.Visible = true;
            cSKU.VisibleIndex = 1;
            // 
            // cCate
            // 
            cCate.Caption = "المجموعة";
            cCate.FieldName = "Category.Name";
            cCate.MinWidth = 19;
            cCate.Name = "cCate";
            cCate.OptionsColumn.AllowEdit = false;
            // 
            // cDefaultStore
            // 
            cDefaultStore.Caption = "المخزن الافتراضي";
            cDefaultStore.FieldName = "Store.Name";
            cDefaultStore.MinWidth = 19;
            cDefaultStore.Name = "cDefaultStore";
            cDefaultStore.Visible = true;
            cDefaultStore.VisibleIndex = 2;
            // 
            // cCompany
            // 
            cCompany.Caption = "الشركة";
            cCompany.FieldName = "Company.Name";
            cCompany.MinWidth = 19;
            cCompany.Name = "cCompany";
            cCompany.Visible = true;
            cCompany.VisibleIndex = 3;
            // 
            // cOrigin
            // 
            cOrigin.Caption = "المنشاء";
            cOrigin.FieldName = "Origin.Name";
            cOrigin.MinWidth = 19;
            cOrigin.Name = "cOrigin";
            cOrigin.Visible = true;
            cOrigin.VisibleIndex = 4;
            // 
            // cColor
            // 
            cColor.Caption = "اللون";
            cColor.FieldName = "Color.Name";
            cColor.MinWidth = 19;
            cColor.Name = "cColor";
            cColor.Visible = true;
            cColor.VisibleIndex = 5;
            // 
            // cSize
            // 
            cSize.Caption = "الحجم";
            cSize.FieldName = "Size.Name";
            cSize.MinWidth = 19;
            cSize.Name = "cSize";
            cSize.Visible = true;
            cSize.VisibleIndex = 6;
            // 
            // Purchases
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gcPurchases);
            Controls.Add(Buttons_UI);
            Name = "Purchases";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(680, 483);
            Controls.SetChildIndex(Buttons_UI, 0);
            Controls.SetChildIndex(gcPurchases, 0);
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).EndInit();
            Buttons_UI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcPurchases).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SearchControl searchControl1;
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
        private DevExpress.XtraGrid.GridControl gcPurchases;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cName;
        private DevExpress.XtraGrid.Columns.GridColumn cSKU;
        private DevExpress.XtraGrid.Columns.GridColumn cCate;
        private DevExpress.XtraGrid.Columns.GridColumn cDefaultStore;
        private DevExpress.XtraGrid.Columns.GridColumn cCompany;
        private DevExpress.XtraGrid.Columns.GridColumn cOrigin;
        private DevExpress.XtraGrid.Columns.GridColumn cColor;
        private DevExpress.XtraGrid.Columns.GridColumn cSize;
    }
}

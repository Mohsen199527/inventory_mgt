namespace inventory_mgt.Pages
{
    partial class Items_pg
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
            DevExpress.XtraEditors.TileItemElement tileItemElement1 = new DevExpress.XtraEditors.TileItemElement();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Items_pg));
            DevExpress.XtraEditors.TileItemElement tileItemElement2 = new DevExpress.XtraEditors.TileItemElement();
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions1 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions2 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            searchControl1 = new DevExpress.XtraEditors.SearchControl();
            gcItems = new DevExpress.XtraGrid.GridControl();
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
            navigationFrame1 = new DevExpress.XtraBars.Navigation.NavigationFrame();
            ItemsPg = new DevExpress.XtraBars.Navigation.NavigationPage();
            splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            tileBar1 = new DevExpress.XtraBars.Navigation.TileBar();
            tileBarGroup2 = new DevExpress.XtraBars.Navigation.TileBarGroup();
            tileBarItem1 = new DevExpress.XtraBars.Navigation.TileBarItem();
            tileBarItem2 = new DevExpress.XtraBars.Navigation.TileBarItem();
            Buttons_UI = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            AddItemPg = new DevExpress.XtraBars.Navigation.NavigationPage();
            EditItemPg = new DevExpress.XtraBars.Navigation.NavigationPage();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gcItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navigationFrame1).BeginInit();
            navigationFrame1.SuspendLayout();
            ItemsPg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).BeginInit();
            splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).BeginInit();
            splitContainerControl1.Panel2.SuspendLayout();
            splitContainerControl1.SuspendLayout();
            Buttons_UI.SuspendLayout();
            SuspendLayout();
            // 
            // searchControl1
            // 
            searchControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl1.Client = gcItems;
            searchControl1.Location = new Point(-73, 11);
            searchControl1.MaximumSize = new Size(649, 49);
            searchControl1.MinimumSize = new Size(184, 49);
            searchControl1.Name = "searchControl1";
            searchControl1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl1.Properties.Client = gcItems;
            searchControl1.Properties.FindDelay = 2000;
            searchControl1.Properties.PopupSizeable = true;
            searchControl1.Properties.ShowClearButton = false;
            searchControl1.Properties.ShowSearchButton = false;
            searchControl1.Size = new Size(250, 49);
            searchControl1.TabIndex = 0;
            // 
            // gcItems
            // 
            gcItems.Dock = DockStyle.Fill;
            gcItems.Location = new Point(0, 0);
            gcItems.MainView = gridView1;
            gcItems.Name = "gcItems";
            gcItems.Size = new Size(190, 382);
            gcItems.TabIndex = 15;
            gcItems.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cName, cSKU, cCate, cDefaultStore, cCompany, cOrigin, cColor, cSize });
            gridView1.DetailHeight = 349;
            gridView1.GridControl = gcItems;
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
            // navigationFrame1
            // 
            navigationFrame1.Controls.Add(ItemsPg);
            navigationFrame1.Controls.Add(AddItemPg);
            navigationFrame1.Controls.Add(EditItemPg);
            navigationFrame1.Dock = DockStyle.Fill;
            navigationFrame1.Location = new Point(0, 82);
            navigationFrame1.Name = "navigationFrame1";
            navigationFrame1.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] { ItemsPg, AddItemPg, EditItemPg });
            navigationFrame1.SelectedPage = ItemsPg;
            navigationFrame1.Size = new Size(688, 464);
            navigationFrame1.TabIndex = 10;
            navigationFrame1.Text = "navigationFrame1";
            // 
            // ItemsPg
            // 
            ItemsPg.Caption = "ItemsPg";
            ItemsPg.Controls.Add(splitContainerControl1);
            ItemsPg.Name = "ItemsPg";
            ItemsPg.Size = new Size(688, 464);
            // 
            // splitContainerControl1
            // 
            splitContainerControl1.CollapsePanel = DevExpress.XtraEditors.SplitCollapsePanel.Panel1;
            splitContainerControl1.Dock = DockStyle.Fill;
            splitContainerControl1.InvertTouchScroll = true;
            splitContainerControl1.Location = new Point(0, 0);
            splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            splitContainerControl1.Panel1.Controls.Add(tileBar1);
            splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            splitContainerControl1.Panel2.Controls.Add(gcItems);
            splitContainerControl1.Panel2.Controls.Add(Buttons_UI);
            splitContainerControl1.Panel2.Text = "Panel2";
            splitContainerControl1.Size = new Size(688, 464);
            splitContainerControl1.SplitterPosition = 450;
            splitContainerControl1.TabIndex = 12;
            // 
            // tileBar1
            // 
            tileBar1.AppearanceText.Options.UseTextOptions = true;
            tileBar1.AppearanceText.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            tileBar1.Dock = DockStyle.Fill;
            tileBar1.DropDownOptions.BeakColor = Color.Empty;
            tileBar1.Groups.Add(tileBarGroup2);
            tileBar1.HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Center;
            tileBar1.ItemPadding = new Padding(3, 5, 3, 5);
            tileBar1.Location = new Point(0, 0);
            tileBar1.MaxId = 2;
            tileBar1.Name = "tileBar1";
            tileBar1.Orientation = Orientation.Vertical;
            tileBar1.Padding = new Padding(22, 15, 22, 15);
            tileBar1.RightToLeft = RightToLeft.No;
            tileBar1.ScrollMode = DevExpress.XtraEditors.TileControlScrollMode.ScrollButtons;
            tileBar1.ShowText = true;
            tileBar1.Size = new Size(450, 464);
            tileBar1.TabIndex = 10;
            tileBar1.Text = "الفيئات";
            tileBar1.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Center;
            // 
            // tileBarGroup2
            // 
            tileBarGroup2.Items.Add(tileBarItem1);
            tileBarGroup2.Items.Add(tileBarItem2);
            tileBarGroup2.Name = "tileBarGroup2";
            // 
            // tileBarItem1
            // 
            tileBarItem1.DropDownOptions.BeakColor = Color.Empty;
            tileItemElement1.AnimateTransition = DevExpress.Utils.DefaultBoolean.True;
            tileItemElement1.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopRight;
            tileItemElement1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.TileControlImageToTextAlignment.None;
            tileItemElement1.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("resource.SvgImage");
            tileItemElement1.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.Full;
            tileItemElement1.Text = "القهوة";
            tileBarItem1.Elements.Add(tileItemElement1);
            tileBarItem1.Id = 0;
            tileBarItem1.ItemSize = DevExpress.XtraBars.Navigation.TileBarItemSize.Wide;
            tileBarItem1.Name = "tileBarItem1";
            // 
            // tileBarItem2
            // 
            tileBarItem2.DropDownOptions.BeakColor = Color.Empty;
            tileItemElement2.AnimateTransition = DevExpress.Utils.DefaultBoolean.True;
            tileItemElement2.ImageOptions.ImageAlignment = DevExpress.XtraEditors.TileItemContentAlignment.TopRight;
            tileItemElement2.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("resource.SvgImage1");
            tileItemElement2.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.Full;
            tileItemElement2.Text = "tileBarItem2";
            tileBarItem2.Elements.Add(tileItemElement2);
            tileBarItem2.Id = 1;
            tileBarItem2.ItemSize = DevExpress.XtraBars.Navigation.TileBarItemSize.Wide;
            tileBarItem2.Name = "tileBarItem2";
            // 
            // Buttons_UI
            // 
            windowsuiButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions1.SvgImage");
            windowsuiButtonImageOptions2.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions2.SvgImage");
            Buttons_UI.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("اضافة", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)1, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton("تعديل", true, windowsuiButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)2, -1, false) });
            Buttons_UI.Controls.Add(searchControl1);
            Buttons_UI.Dock = DockStyle.Bottom;
            Buttons_UI.ForeColor = Color.White;
            Buttons_UI.Location = new Point(0, 382);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(28, 29, 28, 29);
            Buttons_UI.Size = new Size(190, 82);
            Buttons_UI.TabIndex = 14;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // AddItemPg
            // 
            AddItemPg.Caption = "AddItemPg";
            AddItemPg.Name = "AddItemPg";
            AddItemPg.Size = new Size(688, 464);
            // 
            // EditItemPg
            // 
            EditItemPg.Caption = "EditItemPg";
            EditItemPg.Name = "EditItemPg";
            EditItemPg.Size = new Size(688, 464);
            // 
            // Items_pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(navigationFrame1);
            Name = "Items_pg";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(688, 546);
            Controls.SetChildIndex(navigationFrame1, 0);
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gcItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)navigationFrame1).EndInit();
            navigationFrame1.ResumeLayout(false);
            ItemsPg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).EndInit();
            splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).EndInit();
            splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).EndInit();
            splitContainerControl1.ResumeLayout(false);
            Buttons_UI.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraEditors.SearchControl searchControl1;
        private DevExpress.XtraBars.Navigation.NavigationFrame navigationFrame1;
        private DevExpress.XtraBars.Navigation.NavigationPage ItemsPg;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraBars.Navigation.TileBar tileBar1;
        private DevExpress.XtraBars.Navigation.TileBarGroup tileBarGroup2;
        private DevExpress.XtraBars.Navigation.TileBarItem tileBarItem1;
        private DevExpress.XtraBars.Navigation.TileBarItem tileBarItem2;
        private DevExpress.XtraBars.Navigation.NavigationPage AddItemPg;
        private DevExpress.XtraBars.Navigation.NavigationPage EditItemPg;
        private DevExpress.XtraGrid.GridControl gcItems;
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
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
    }
}

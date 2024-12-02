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
            PurchaseNavigation = new DevExpress.XtraBars.Navigation.NavigationFrame();
            PurchasePg = new DevExpress.XtraBars.Navigation.NavigationPage();
            gcPurchases = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cCode = new DevExpress.XtraGrid.Columns.GridColumn();
            cInvoiceDate = new DevExpress.XtraGrid.Columns.GridColumn();
            cSupplier = new DevExpress.XtraGrid.Columns.GridColumn();
            cPostPaid = new DevExpress.XtraGrid.Columns.GridColumn();
            cDetails = new DevExpress.XtraGrid.Columns.GridColumn();
            cTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            AddPurchasePg = new DevExpress.XtraBars.Navigation.NavigationPage();
            PreviewPurchasePg = new DevExpress.XtraBars.Navigation.NavigationPage();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).BeginInit();
            Buttons_UI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PurchaseNavigation).BeginInit();
            PurchaseNavigation.SuspendLayout();
            PurchasePg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gcPurchases).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // searchControl1
            // 
            searchControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl1.Client = gcPurchases;
            searchControl1.Location = new Point(419, 12);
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
            Buttons_UI.ForeColor = Color.White;
            Buttons_UI.Location = new Point(0, 319);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(28, 29, 28, 29);
            Buttons_UI.Size = new Size(680, 82);
            Buttons_UI.TabIndex = 15;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // PurchaseNavigation
            // 
            PurchaseNavigation.Controls.Add(PurchasePg);
            PurchaseNavigation.Controls.Add(AddPurchasePg);
            PurchaseNavigation.Controls.Add(PreviewPurchasePg);
            PurchaseNavigation.Dock = DockStyle.Fill;
            PurchaseNavigation.Location = new Point(0, 82);
            PurchaseNavigation.Name = "PurchaseNavigation";
            PurchaseNavigation.Pages.AddRange(new DevExpress.XtraBars.Navigation.NavigationPageBase[] { PurchasePg, AddPurchasePg, PreviewPurchasePg });
            PurchaseNavigation.SelectedPage = PurchasePg;
            PurchaseNavigation.Size = new Size(680, 401);
            PurchaseNavigation.TabIndex = 17;
            PurchaseNavigation.Text = "navigationFrame1";
            // 
            // PurchasePg
            // 
            PurchasePg.Caption = "PurchasePg";
            PurchasePg.Controls.Add(gcPurchases);
            PurchasePg.Controls.Add(Buttons_UI);
            PurchasePg.Name = "PurchasePg";
            PurchasePg.Size = new Size(680, 401);
            // 
            // gcPurchases
            // 
            gcPurchases.Dock = DockStyle.Fill;
            gcPurchases.Location = new Point(0, 0);
            gcPurchases.MainView = gridView1;
            gcPurchases.Name = "gcPurchases";
            gcPurchases.Size = new Size(680, 319);
            gcPurchases.TabIndex = 17;
            gcPurchases.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cCode, cInvoiceDate, cSupplier, cPostPaid, cDetails, cTotal });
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
            // cCode
            // 
            cCode.Caption = "رمز الفاتورة";
            cCode.FieldName = "Code";
            cCode.MinWidth = 19;
            cCode.Name = "cCode";
            cCode.Visible = true;
            cCode.VisibleIndex = 0;
            // 
            // cInvoiceDate
            // 
            cInvoiceDate.Caption = "تاريخ الفاتورة";
            cInvoiceDate.FieldName = "InvoiceDate";
            cInvoiceDate.MinWidth = 19;
            cInvoiceDate.Name = "cInvoiceDate";
            cInvoiceDate.Visible = true;
            cInvoiceDate.VisibleIndex = 1;
            // 
            // cSupplier
            // 
            cSupplier.Caption = "المورد";
            cSupplier.FieldName = "SupplierID";
            cSupplier.MinWidth = 19;
            cSupplier.Name = "cSupplier";
            cSupplier.Visible = true;
            cSupplier.VisibleIndex = 2;
            // 
            // cPostPaid
            // 
            cPostPaid.Caption = "آجل";
            cPostPaid.FieldName = "PostPaid";
            cPostPaid.MinWidth = 19;
            cPostPaid.Name = "cPostPaid";
            cPostPaid.Visible = true;
            cPostPaid.VisibleIndex = 3;
            // 
            // cDetails
            // 
            cDetails.Caption = "البيان";
            cDetails.FieldName = "Details";
            cDetails.MinWidth = 19;
            cDetails.Name = "cDetails";
            cDetails.Visible = true;
            cDetails.VisibleIndex = 4;
            // 
            // cTotal
            // 
            cTotal.Caption = "الاجمالي";
            cTotal.FieldName = "Total";
            cTotal.MinWidth = 19;
            cTotal.Name = "cTotal";
            cTotal.Visible = true;
            cTotal.VisibleIndex = 5;
            // 
            // AddPurchasePg
            // 
            AddPurchasePg.Caption = "AddPurchasePg";
            AddPurchasePg.Name = "AddPurchasePg";
            AddPurchasePg.Size = new Size(680, 401);
            // 
            // PreviewPurchasePg
            // 
            PreviewPurchasePg.Caption = "PreviewPurchasePg";
            PreviewPurchasePg.Name = "PreviewPurchasePg";
            PreviewPurchasePg.Size = new Size(680, 401);
            // 
            // Purchases_pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(PurchaseNavigation);
            Name = "Purchases_pg";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(680, 483);
            Controls.SetChildIndex(PurchaseNavigation, 0);
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).EndInit();
            Buttons_UI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)PurchaseNavigation).EndInit();
            PurchaseNavigation.ResumeLayout(false);
            PurchasePg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gcPurchases).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SearchControl searchControl1;
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
        private DevExpress.XtraBars.Navigation.NavigationFrame PurchaseNavigation;
        private DevExpress.XtraBars.Navigation.NavigationPage PurchasePg;
        private DevExpress.XtraBars.Navigation.NavigationPage AddPurchasePg;
        private DevExpress.XtraBars.Navigation.NavigationPage PreviewPurchasePg;
        private DevExpress.XtraGrid.GridControl gcPurchases;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cCode;
        private DevExpress.XtraGrid.Columns.GridColumn cInvoiceDate;
        private DevExpress.XtraGrid.Columns.GridColumn cSupplier;
        private DevExpress.XtraGrid.Columns.GridColumn cPostPaid;
        private DevExpress.XtraGrid.Columns.GridColumn cDetails;
        private DevExpress.XtraGrid.Columns.GridColumn cTotal;
    }
}

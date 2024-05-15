namespace inventory_mgt.Pages
{
    partial class Stores_pg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Stores_pg));
            DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions windowsuiButtonImageOptions2 = new DevExpress.XtraBars.Docking2010.WindowsUIButtonImageOptions();
            Buttons_UI = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            searchControl1 = new DevExpress.XtraEditors.SearchControl();
            gcStores = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cName = new DevExpress.XtraGrid.Columns.GridColumn();
            cPhoneNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            cEmail = new DevExpress.XtraGrid.Columns.GridColumn();
            cAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            cHasTelegram = new DevExpress.XtraGrid.Columns.GridColumn();
            cHasWhatsapp = new DevExpress.XtraGrid.Columns.GridColumn();
            repositoryItemToggleSwitch1 = new DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch();
            cHasViber = new DevExpress.XtraGrid.Columns.GridColumn();
            cIsUsed = new DevExpress.XtraGrid.Columns.GridColumn();
            Buttons_UI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gcStores).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemToggleSwitch1).BeginInit();
            SuspendLayout();
            // 
            // Buttons_UI
            // 
            windowsuiButtonImageOptions1.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions1.SvgImage");
            windowsuiButtonImageOptions2.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("windowsuiButtonImageOptions2.SvgImage");
            Buttons_UI.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("اضافة", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)1, -1, false), new DevExpress.XtraBars.Docking2010.WindowsUIButton("تعديل", true, windowsuiButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, (short)2, -1, false) });
            Buttons_UI.Controls.Add(searchControl1);
            Buttons_UI.Dock = DockStyle.Bottom;
            Buttons_UI.Location = new Point(0, 383);
            Buttons_UI.Name = "Buttons_UI";
            Buttons_UI.Padding = new Padding(28, 29, 28, 29);
            Buttons_UI.Size = new Size(680, 82);
            Buttons_UI.TabIndex = 5;
            Buttons_UI.Text = "windowsuiButtonPanel1";
            // 
            // searchControl1
            // 
            searchControl1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchControl1.Client = gcStores;
            searchControl1.Location = new Point(410, 14);
            searchControl1.MaximumSize = new Size(649, 49);
            searchControl1.MinimumSize = new Size(184, 49);
            searchControl1.Name = "searchControl1";
            searchControl1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Repository.ClearButton(), new DevExpress.XtraEditors.Repository.SearchButton() });
            searchControl1.Properties.Client = gcStores;
            searchControl1.Properties.FindDelay = 2000;
            searchControl1.Properties.PopupSizeable = true;
            searchControl1.Size = new Size(250, 49);
            searchControl1.TabIndex = 0;
            // 
            // gcStores
            // 
            gcStores.Dock = DockStyle.Fill;
            gcStores.Location = new Point(0, 82);
            gcStores.MainView = gridView1;
            gcStores.Name = "gcStores";
            gcStores.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repositoryItemToggleSwitch1 });
            gcStores.Size = new Size(680, 301);
            gcStores.TabIndex = 6;
            gcStores.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cName, cPhoneNumber, cEmail, cAddress, cHasTelegram, cHasWhatsapp, cHasViber, cIsUsed });
            gridView1.DetailHeight = 349;
            gridView1.GridControl = gcStores;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsFind.Condition = DevExpress.Data.Filtering.FilterCondition.Contains;
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowIndicator = false;
            // 
            // cID
            // 
            cID.Caption = "ID";
            cID.FieldName = "ID";
            cID.MinWidth = 19;
            cID.Name = "cID";
            // 
            // cName
            // 
            cName.Caption = "اسم المخزن";
            cName.FieldName = "Name";
            cName.MinWidth = 19;
            cName.Name = "cName";
            cName.Visible = true;
            cName.VisibleIndex = 0;
            // 
            // cPhoneNumber
            // 
            cPhoneNumber.Caption = "رقم الهاتف";
            cPhoneNumber.FieldName = "PhoneNumber";
            cPhoneNumber.MinWidth = 19;
            cPhoneNumber.Name = "cPhoneNumber";
            cPhoneNumber.Visible = true;
            cPhoneNumber.VisibleIndex = 1;
            // 
            // cEmail
            // 
            cEmail.Caption = "بريد الالكتروني";
            cEmail.FieldName = "Email";
            cEmail.MinWidth = 19;
            cEmail.Name = "cEmail";
            cEmail.Visible = true;
            cEmail.VisibleIndex = 2;
            // 
            // cAddress
            // 
            cAddress.Caption = "العنوان";
            cAddress.FieldName = "Address";
            cAddress.MinWidth = 19;
            cAddress.Name = "cAddress";
            cAddress.Visible = true;
            cAddress.VisibleIndex = 3;
            // 
            // cHasTelegram
            // 
            cHasTelegram.Caption = "تيليجرام";
            cHasTelegram.ColumnEdit = repositoryItemToggleSwitch1;
            cHasTelegram.FieldName = "HasTelegram";
            cHasTelegram.MinWidth = 19;
            cHasTelegram.Name = "cHasTelegram";
            cHasTelegram.Visible = true;
            cHasTelegram.VisibleIndex = 4;
            // 
            // cHasWhatsapp
            // 
            cHasWhatsapp.Caption = "واتساب";
            cHasWhatsapp.ColumnEdit = repositoryItemToggleSwitch1;
            cHasWhatsapp.FieldName = "HasWhatsapp";
            cHasWhatsapp.MinWidth = 19;
            cHasWhatsapp.Name = "cHasWhatsapp";
            cHasWhatsapp.Visible = true;
            cHasWhatsapp.VisibleIndex = 5;
            // 
            // repositoryItemToggleSwitch1
            // 
            repositoryItemToggleSwitch1.AutoHeight = false;
            repositoryItemToggleSwitch1.Name = "repositoryItemToggleSwitch1";
            repositoryItemToggleSwitch1.OffText = "Off";
            repositoryItemToggleSwitch1.OnText = "On";
            // 
            // cHasViber
            // 
            cHasViber.Caption = "فايبر";
            cHasViber.ColumnEdit = repositoryItemToggleSwitch1;
            cHasViber.FieldName = "HasViber";
            cHasViber.MinWidth = 19;
            cHasViber.Name = "cHasViber";
            cHasViber.Visible = true;
            cHasViber.VisibleIndex = 6;
            // 
            // cIsUsed
            // 
            cIsUsed.Caption = "الحالة";
            cIsUsed.ColumnEdit = repositoryItemToggleSwitch1;
            cIsUsed.FieldName = "IsUsed";
            cIsUsed.MinWidth = 19;
            cIsUsed.Name = "cIsUsed";
            cIsUsed.Visible = true;
            cIsUsed.VisibleIndex = 7;
            // 
            // Stores_pg
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gcStores);
            Controls.Add(Buttons_UI);
            Name = "Stores_pg";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(680, 465);
            Controls.SetChildIndex(Buttons_UI, 0);
            Controls.SetChildIndex(gcStores, 0);
            Buttons_UI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)searchControl1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gcStores).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repositoryItemToggleSwitch1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Buttons_UI;
        private DevExpress.XtraGrid.GridControl gcStores;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.SearchControl searchControl1;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cName;
        private DevExpress.XtraGrid.Columns.GridColumn cPhoneNumber;
        private DevExpress.XtraGrid.Columns.GridColumn cEmail;
        private DevExpress.XtraGrid.Columns.GridColumn cAddress;
        private DevExpress.XtraGrid.Columns.GridColumn cHasTelegram;
        private DevExpress.XtraGrid.Columns.GridColumn cHasWhatsapp;
        private DevExpress.XtraGrid.Columns.GridColumn cHasViber;
        private DevExpress.XtraGrid.Columns.GridColumn cIsUsed;
        private DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch repositoryItemToggleSwitch1;
    }
}

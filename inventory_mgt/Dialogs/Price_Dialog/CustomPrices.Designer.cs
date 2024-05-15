namespace inventory_mgt.Dialogs.Price_Dialog
{
    partial class CustomizePrices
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
            gcPrices = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            cID = new DevExpress.XtraGrid.Columns.GridColumn();
            cPriceName = new DevExpress.XtraGrid.Columns.GridColumn();
            repoLkpPriceName = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            cValue = new DevExpress.XtraGrid.Columns.GridColumn();
            repoCalc = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            cDiscount = new DevExpress.XtraGrid.Columns.GridColumn();
            cItemUnitID = new DevExpress.XtraGrid.Columns.GridColumn();
            cDefault = new DevExpress.XtraGrid.Columns.GridColumn();
            repoDefault = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            cDelete = new DevExpress.XtraGrid.Columns.GridColumn();
            repoBtnDelete = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            btnBack = new DevExpress.XtraEditors.SimpleButton();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)gcPrices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoLkpPriceName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoCalc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoDefault).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnDelete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            SuspendLayout();
            // 
            // gcPrices
            // 
            gcPrices.EmbeddedNavigator.Margin = new Padding(2);
            gcPrices.Location = new Point(12, 12);
            gcPrices.MainView = gridView1;
            gcPrices.Name = "gcPrices";
            gcPrices.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoLkpPriceName, repoCalc, repoBtnDelete, repoDefault });
            gcPrices.Size = new Size(758, 427);
            gcPrices.TabIndex = 0;
            gcPrices.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { cID, cPriceName, cValue, cDiscount, cItemUnitID, cDefault, cDelete });
            gridView1.DetailHeight = 349;
            gridView1.GridControl = gcPrices;
            gridView1.Name = "gridView1";
            gridView1.NewItemRowText = "اضافة سعر ";
            gridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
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
            // cPriceName
            // 
            cPriceName.Caption = "السعر";
            cPriceName.ColumnEdit = repoLkpPriceName;
            cPriceName.FieldName = "PriceNameID";
            cPriceName.MinWidth = 19;
            cPriceName.Name = "cPriceName";
            cPriceName.Visible = true;
            cPriceName.VisibleIndex = 0;
            // 
            // repoLkpPriceName
            // 
            repoLkpPriceName.AutoHeight = false;
            repoLkpPriceName.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoLkpPriceName.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("ID", "ID", 19, DevExpress.Utils.FormatType.None, "", false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name", "السعر", 19, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default) });
            repoLkpPriceName.DisplayMember = "Name";
            repoLkpPriceName.Name = "repoLkpPriceName";
            repoLkpPriceName.NullText = "اختر السعر";
            repoLkpPriceName.ValueMember = "ID";
            // 
            // cValue
            // 
            cValue.Caption = "القيمة";
            cValue.ColumnEdit = repoCalc;
            cValue.FieldName = "Value";
            cValue.MinWidth = 19;
            cValue.Name = "cValue";
            cValue.Visible = true;
            cValue.VisibleIndex = 1;
            // 
            // repoCalc
            // 
            repoCalc.AutoHeight = false;
            repoCalc.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            repoCalc.Name = "repoCalc";
            // 
            // cDiscount
            // 
            cDiscount.Caption = "التخفيض";
            cDiscount.ColumnEdit = repoCalc;
            cDiscount.FieldName = "Discount";
            cDiscount.MinWidth = 19;
            cDiscount.Name = "cDiscount";
            cDiscount.Visible = true;
            cDiscount.VisibleIndex = 2;
            // 
            // cItemUnitID
            // 
            cItemUnitID.Caption = "الوحدة";
            cItemUnitID.FieldName = "ItemUnitID";
            cItemUnitID.MinWidth = 19;
            cItemUnitID.Name = "cItemUnitID";
            // 
            // cDefault
            // 
            cDefault.ColumnEdit = repoDefault;
            cDefault.FieldName = "Default";
            cDefault.MinWidth = 19;
            cDefault.Name = "cDefault";
            cDefault.Visible = true;
            cDefault.VisibleIndex = 3;
            // 
            // repoDefault
            // 
            repoDefault.AutoHeight = false;
            repoDefault.Name = "repoDefault";
            // 
            // cDelete
            // 
            cDelete.ColumnEdit = repoBtnDelete;
            cDelete.MinWidth = 19;
            cDelete.Name = "cDelete";
            cDelete.Visible = true;
            cDelete.VisibleIndex = 4;
            // 
            // repoBtnDelete
            // 
            repoBtnDelete.AutoHeight = false;
            repoBtnDelete.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete) });
            repoBtnDelete.Name = "repoBtnDelete";
            repoBtnDelete.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            // 
            // layoutControl1
            // 
            layoutControl1.Controls.Add(btnBack);
            layoutControl1.Controls.Add(gcPrices);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(782, 517);
            layoutControl1.TabIndex = 1;
            layoutControl1.Text = "layoutControl1";
            // 
            // btnBack
            // 
            btnBack.Appearance.BackColor = Color.DodgerBlue;
            btnBack.Appearance.Options.UseBackColor = true;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Location = new Point(12, 443);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(157, 62);
            btnBack.StyleController = layoutControl1;
            btnBack.TabIndex = 2;
            btnBack.Text = "رجوع";
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem2, emptySpaceItem1 });
            Root.Name = "Root";
            Root.Size = new Size(782, 517);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = gcPrices;
            layoutControlItem1.Location = new Point(0, 0);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(762, 431);
            layoutControlItem1.TextSize = new Size(0, 0);
            layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btnBack;
            layoutControlItem2.Location = new Point(0, 431);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(161, 66);
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.AllowHotTrack = false;
            emptySpaceItem1.Location = new Point(161, 431);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(601, 66);
            emptySpaceItem1.TextSize = new Size(0, 0);
            // 
            // CustomizePrices
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(layoutControl1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "CustomizePrices";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(782, 517);
            ((System.ComponentModel.ISupportInitialize)gcPrices).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoLkpPriceName).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoCalc).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoDefault).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoBtnDelete).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gcPrices;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.SimpleButton btnBack;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraGrid.Columns.GridColumn cID;
        private DevExpress.XtraGrid.Columns.GridColumn cPriceName;
        private DevExpress.XtraGrid.Columns.GridColumn cValue;
        private DevExpress.XtraGrid.Columns.GridColumn cDiscount;
        private DevExpress.XtraGrid.Columns.GridColumn cItemUnitID;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repoLkpPriceName;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repoCalc;
        private DevExpress.XtraGrid.Columns.GridColumn cDelete;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repoBtnDelete;
        private DevExpress.XtraGrid.Columns.GridColumn cDefault;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repoDefault;
    }
}

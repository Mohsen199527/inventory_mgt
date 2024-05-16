namespace inventory_mgt.Pages
{
    partial class BasedPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BasedPage));
            Navigation_Back = new DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel();
            SuspendLayout();
            // 
            // Navigation_Back
            // 
            windowsuiButtonImageOptions1.Image = (Image)resources.GetObject("windowsuiButtonImageOptions1.Image");
            Navigation_Back.Buttons.AddRange(new DevExpress.XtraEditors.ButtonPanel.IBaseButton[] { new DevExpress.XtraBars.Docking2010.WindowsUIButton("", true, windowsuiButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, true, null, true, false, true, null, -1, false) });
            Navigation_Back.ContentAlignment = ContentAlignment.MiddleLeft;
            Navigation_Back.Dock = DockStyle.Top;
            Navigation_Back.ForeColor = Color.White;
            Navigation_Back.Location = new Point(0, 0);
            Navigation_Back.Margin = new Padding(4, 5, 4, 5);
            Navigation_Back.Name = "Navigation_Back";
            Navigation_Back.Padding = new Padding(28, 29, 28, 29);
            Navigation_Back.Size = new Size(606, 82);
            Navigation_Back.TabIndex = 3;
            Navigation_Back.Text = "windowsuiButtonPanel1";
            // 
            // BasedPage
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Navigation_Back);
            Margin = new Padding(4, 5, 4, 5);
            Name = "BasedPage";
            Size = new Size(606, 612);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.Docking2010.WindowsUIButtonPanel Navigation_Back;
    }
}

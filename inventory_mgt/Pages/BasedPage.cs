namespace inventory_mgt.Pages
{
    public partial class BasedPage : DevExpress.XtraEditors.XtraUserControl
    {
        public BasedPage()
        {
            InitializeComponent();
            Navigation_Back.ButtonClick += Navigation_Back_ButtonClick;
        }
        public BasedPage(bool IsNavigation = true)
        {
            InitializeComponent();
            Navigation_Back.Visible = IsNavigation;
            Navigation_Back.ButtonClick += Navigation_Back_ButtonClick;
        }

        public virtual void Navigation_Back_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            Shared.SelectedRowID = Guid.Empty;
        }



    }
}

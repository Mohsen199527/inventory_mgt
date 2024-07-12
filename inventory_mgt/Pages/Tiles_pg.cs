namespace inventory_mgt.Pages
{
    public partial class Tiles_pg : BasedPage
    {
        public Tiles_pg() : base(IsNavigation: false)
        {
            InitializeComponent();
            InitEvent();
        }

        private void InitEvent()
        {
            Store_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[3];
            };
            Unit_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[4];
            };
            Category_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[5];
            };
            Item_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[6];
            };
            Color_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[7];
            };

            Size_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[8];
            };

            Origin_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[9];
            };

            Company_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[10];
            };

            Purchase_Tile.ItemClick += (object sender, DevExpress.XtraEditors.TileItemEventArgs e) =>
            {
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[11];
            };

        }

    }
}

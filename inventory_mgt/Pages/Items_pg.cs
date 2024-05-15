using DevExpress.Utils;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraEditors;
using inventory.core.Models;
using inventory_mgt.ViewModels;
using System.ComponentModel;
using System.Printing;

namespace inventory_mgt.Pages
{
    public partial class Items_pg : BasedPage
    {
        private ItemsViewModel viewModel = new ItemsViewModel();
        public Items_pg()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
            InitTileBars();
        }

        private void InitBinding()
        {
            gcItems.DataBindings.Add(nameof(gcItems.DataSource), viewModel, nameof(viewModel.FilterItems), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            Buttons_UI.ButtonClick += Buttons_UI_ButtonClick;
        }
        public override void Navigation_Back_ButtonClick(object sender, ButtonEventArgs e)
        {
            try
            {
                base.Navigation_Back_ButtonClick(sender, e);
                Shared.NavigationFrame!.SelectedPage = Shared.NavigationPages[1];
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }

        }

        private void Buttons_UI_ButtonClick(object sender, DevExpress.XtraBars.Docking2010.ButtonEventArgs e)
        {
            try
            {
                switch ((Int16)e.Button.Properties.Tag)
                {
                    case (Int16)ButtonUI.AddStore:
                        AddItemPg.Controls.Add(new AddItem(Back) { Dock = DockStyle.Fill });
                        navigationFrame1.SelectedPage = AddItemPg;
                        break;
                    case (Int16)ButtonUI.ModifyStore:
                        GetSelectedRowID();
                        EditItemPg.Controls.Add(new ModifyItem(Back) { Dock = DockStyle.Fill });
                        navigationFrame1.SelectedPage = EditItemPg;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }

        }

        private void InitTileBars()
        {
            var _group = InitGroup();
            TileItemForAllItems(_group);
            TileGroups(_group);
            tileBar1.Groups.Add(_group);
        }

        private void TileItemForAllItems(TileGroup group)
        {
            tileBar1.Groups.Clear();
            var _group = InitGroup();
            var _allItem = new TileItem() { Tag = Guid.Empty, Text = "الكل", ItemSize = TileItemSize.Wide, AllowSelectAnimation = true, TextAlignment = TileItemContentAlignment.BottomLeft };
            tileBar1.ItemSize = 120;
            tileBar1.WideTileWidth = 300;
            _allItem.AppearanceItem.Normal.BackColor = Color.Transparent;
            _allItem.AppearanceItem.Hovered.BackColor = Color.FromArgb(225, Color.DodgerBlue);
            _allItem.AppearanceItem.Selected.BackColor = Color.Transparent;
            _allItem.AppearanceItem.Normal.BorderColor = Color.FromArgb(225, Color.DodgerBlue);
            _allItem.BorderVisibility = TileItemBorderVisibility.Always;
            _allItem.ItemClick += (object sender, TileItemEventArgs e) =>
            {
                viewModel.Filter(e.Item.Tag.ToString());
                gcItems.RefreshDataSource(); gcItems.Refresh();
            };
            group.Items.Add(_allItem);
        }

        private void TileGroups(TileGroup group)
        {
            viewModel.Categories?.ToList().ForEach(c =>
            {
                var _category = new TileItem() { Tag = c.ID, Text = c.Name, ItemSize = TileItemSize.Wide, AllowSelectAnimation = true, TextAlignment = TileItemContentAlignment.BottomLeft };
                _category.AppearanceItem.Normal.BackColor = Color.Transparent;
                _category.AppearanceItem.Hovered.BackColor = Color.FromArgb(225, Color.DodgerBlue);
                _category.AppearanceItem.Selected.BackColor = Color.Transparent;
                _category.AppearanceItem.Normal.BorderColor = Color.FromArgb(225, Color.DodgerBlue);
                _category.BorderVisibility = TileItemBorderVisibility.Always;
                _category.ItemClick += (object sender, TileItemEventArgs e) =>
                {
                    viewModel.Filter(e.Item.Tag.ToString());
                    gcItems.RefreshDataSource(); gcItems.Refresh();
                };
                group.Items.Add(_category);
            });
        }

        private TileGroup InitGroup()
        {
            return new DevExpress.XtraEditors.TileGroup();
        }

        private void GetSelectedRowID()
        {
            Shared.SelectedRowID = (Guid)gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ID");
        }

        private void Back()
        {
            navigationFrame1.SelectedPage = ItemsPg;
            viewModel.Load();
            gcItems.Refresh();
        }

        private enum ButtonUI
        {
            AddStore = 1,
            ModifyStore = 2,
        }
    }
}

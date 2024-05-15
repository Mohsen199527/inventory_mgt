using DevExpress.XtraEditors;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Dialogs.Category
{
    public partial class ModifyCategory : XtraUserControl
    {
        private readonly ModifyCategoryViewModel viewModel = new ModifyCategoryViewModel();
        public ModifyCategory()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtCategoryName.DataBindings.Add(nameof(txtCategoryName.Text), viewModel, nameof(viewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
            lkpMainCategory.DataBindings.Add(nameof(lkpMainCategory.EditValue), viewModel, nameof(viewModel.Cate), true, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void InitEvent()
        {
            btnModify.Click += BtnModify_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            try
            {
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }

        private void BtnModify_Click(object? sender, EventArgs e)
        {
            try
            {
                viewModel.Update();
                Shared.ShowMessage("تم تعديل الفئة");
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }
    }
}

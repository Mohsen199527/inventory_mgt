using DevExpress.XtraEditors;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Dialogs.Category
{
    public partial class AddCategory : XtraUserControl
    {
        private readonly AddCategoryViewModel viewModel = new AddCategoryViewModel();
        public AddCategory()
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
            btnAdd.Click += BtnAdd_Click;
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

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                viewModel.AddCategory();
                Shared.ShowMessage("تم اضافة فئة");
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }
    }
}

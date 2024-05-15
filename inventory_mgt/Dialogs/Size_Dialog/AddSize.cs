using inventory_mgt.ViewModels;

namespace inventory_mgt.Dialogs.Size_Dialog
{
    public partial class AddSize : DevExpress.XtraEditors.XtraUserControl
    {
        private AddSizeViewModel viewModel = new AddSizeViewModel();
        public AddSize()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitBinding()
        {
            txtCategoryName.DataBindings.Add(nameof(txtCategoryName.Text), viewModel, nameof(viewModel.Name), true, DataSourceUpdateMode.OnPropertyChanged);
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
                viewModel.Save();
                Shared.ShowMessage("تم اضافة الحجم");
                Shared.CloseDialog(this);
            }
            catch (Exception ex)
            {
                Shared.ShowMessage(ex.Message);
            }
        }
    }
}

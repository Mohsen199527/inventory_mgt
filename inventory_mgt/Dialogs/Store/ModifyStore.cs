namespace inventory_mgt.Dialogs.Store
{
    public partial class ModifyStore : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly ViewModels.ModifyStoreViewModel viewModel = new ViewModels.ModifyStoreViewModel();

        public ModifyStore()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }

        private void InitEvent()
        {
            btnModify.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                viewModel.Update();
                Shared.ShowMessage("تم تعديل المخزن");
                Shared.CloseDialog(this);
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }

            };
            btnCancel.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                    Shared.CloseDialog(this);
                }
                catch (Exception ex)
                {
                    Shared.ShowMessage(ex.Message);
                }

            };
        }

        private void InitBinding()
        {
            txtAddress.DataBindings.Add(nameof(txtAddress.Text), viewModel, nameof(viewModel.Address), true, DataSourceUpdateMode.OnPropertyChanged);
            txtEmail.DataBindings.Add(nameof(txtEmail.Text), viewModel, nameof(viewModel.Email), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPhoneNumber.DataBindings.Add(nameof(txtPhoneNumber.Text), viewModel, nameof(viewModel.PhoneNumber), true, DataSourceUpdateMode.OnPropertyChanged);
            txtStoreName.DataBindings.Add(nameof(txtStoreName.Text), viewModel, nameof(viewModel.StoreName), true, DataSourceUpdateMode.OnPropertyChanged);
            tglTelegram.DataBindings.Add(nameof(tglTelegram.EditValue), viewModel, nameof(viewModel.HasTelegram), true, DataSourceUpdateMode.OnPropertyChanged);
            tglViber.DataBindings.Add(nameof(tglViber.EditValue), viewModel, nameof(viewModel.HasViber), true, DataSourceUpdateMode.OnPropertyChanged);
            tglWhatsapp.DataBindings.Add(nameof(tglWhatsapp.EditValue), viewModel, nameof(viewModel.HasWhatsapp), true, DataSourceUpdateMode.OnPropertyChanged);
            tglUsing.DataBindings.Add(nameof(tglUsing.EditValue), viewModel, nameof(viewModel.IsUsed), true, DataSourceUpdateMode.OnPropertyChanged);
        }
    }
}

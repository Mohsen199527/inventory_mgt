using inventory_mgt.ViewModels;
namespace inventory_mgt.Dialogs.Units
{
    public partial class AddUnit : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly AddUnitViewModel viewModel = new AddUnitViewModel();
        public AddUnit()
        {
            InitializeComponent();
            InitEvent();
            InitBinding();
        }
        private void InitBinding()
        {
            txtUnitName.DataBindings.Add(nameof(txtUnitName.Text), viewModel, nameof(viewModel.UnitName), true, DataSourceUpdateMode.OnPropertyChanged);
            tglIsVisable.DataBindings.Add(nameof(tglIsVisable.EditValue), viewModel, nameof(viewModel.IsVisability), true, DataSourceUpdateMode.OnPropertyChanged);
        }
        private void InitEvent()
        {
            btnAdd.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                    viewModel.AddUnit();
                    Shared.ShowMessage("تم اضافة وحدة");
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
    }
}

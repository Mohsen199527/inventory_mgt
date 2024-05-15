using DevExpress.Dialogs.Core.View;
using inventory_mgt.ViewModels;

namespace inventory_mgt.Dialogs.Units
{
    public partial class ModifyUnit : DevExpress.XtraEditors.XtraUserControl
    {
        private readonly ModifyUnitViewModel viewModel = new ModifyUnitViewModel();
        public ModifyUnit()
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
            btnModify.Click += (object? sender, EventArgs e) =>
            {
                try
                {
                    viewModel.Update();
                    Shared.ShowMessage("تم تعديل الوحدة");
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

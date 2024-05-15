using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventory_mgt.Controls
{
    public partial class CustomGridLookupEdit : DevExpress.XtraEditors.GridLookUpEdit,INotifyPropertyChanged
    {
        public CustomGridLookupEdit()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        private object? _datasource; 
        public object? DataSource
        {
            get 
            { 
                return _datasource; 
            }
            set 
            { 
                _datasource = value;
                this.Properties.DataSource = value;
                OnPropertyChanged(nameof(DataSource));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}

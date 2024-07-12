using DevExpress.XtraEditors.Repository;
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
    public partial class CustomRepoSearchLookupEdit : RepositoryItemSearchLookUpEdit ,INotifyPropertyChanged, IBindableComponent
    {
        public CustomRepoSearchLookupEdit()
        {
            InitializeComponent();
        }
        //private object? _sources;
        //public object? Sources
        //{
        //    get
        //    {
        //        return _sources;
        //    }
        //    set
        //    {
        //        _sources = value;
        //        this.DataSource = value;
        //        OnPropertyChanged(nameof(Sources));
        //        OnPropertyChanged(nameof(DataSource));
        //    }
        //}

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private BindingContext? bindingContext;
        private ControlBindingsCollection? dataBindings;

        [Browsable(false)]
        public BindingContext? BindingContext
        {
            get
            {
                if (bindingContext == null)
                {
                    bindingContext = new BindingContext();
                }
                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ControlBindingsCollection? DataBindings
        {
            get
            {
                if (dataBindings == null)
                {
                    dataBindings = new ControlBindingsCollection(this);
                }
                return dataBindings;
            }
        }

        public new ISite? Site { get; set; }
        public new event EventHandler? Disposed;
        public new void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}

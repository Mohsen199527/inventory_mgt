using DevExpress.XtraSpreadsheet.Model;
using inventory.core.Application.Category_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    internal class ModifyCategoryViewModel : INotifyPropertyChanged
    {
        private readonly CategoryServices services = new CategoryServices(new CategoryService());

        private Guid _id;
        private string? _name;
        private Guid? _categoryID;
        private bool _status;
        private Category? _cate;

        public Guid ID
        {
            get { return _id; }
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnProp(nameof(ID));
                }
            }
        }

        public string? Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnProp(nameof(Name));
                }
            }
        }

        public Guid? CategoryID
        {
            get { return _categoryID; }
            set
            {
                if (_categoryID != value)
                {
                    _categoryID = value;
                    OnProp(nameof(CategoryID));
                }
            }
        }

        public bool Status
        {
            get { return _status; }
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnProp(nameof(Status));
                }
            }
        }

        public Category? Cate
        {
            get { return _cate; }
            set
            {
                if (_cate != value)
                {
                    _cate = value;
                    OnProp(nameof(Cate));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ModifyCategoryViewModel()
        {
            Load();
        }

        public void Load()
        {
            FillCategoryInFields(services.GetCategory(Shared.SelectedRowID) ?? new Category());
        }

        public void FillCategoryInFields(Category category)
        {
            this.Cate = category.ParentCategory;
            this.CategoryID = category.CategoryID != Guid.Empty && category.CategoryID != null ? (Guid)category.CategoryID.GetValueOrDefault() : null ;
            this.ID = category.ID;
            this.Name = category.Name;
            this.Status = category.Status;
        }

        public void Update()
        {
            var _category = new Category()
            {
                ParentCategory = this.Cate,
                CategoryID = this.Cate?.CategoryID,
                ID = this.ID,
                Name = this.Name,
                Status = false
            };
            services.UpdateCategory(_category);
        }
    }
}

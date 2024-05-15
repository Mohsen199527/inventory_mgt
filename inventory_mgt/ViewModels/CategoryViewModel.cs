using DevExpress.XtraRichEdit.Import.Html;
using inventory.core.Application.Category_usercase;
using inventory.core.Models;
using inventory.services;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace inventory_mgt.ViewModels
{
    public class CategoryViewModel : INotifyPropertyChanged
    {

        private readonly CategoryServices servicses = new CategoryServices(new CategoryService());
        private List<Category> _Categories = new List<Category>();
        public List<Category> Categories
        {
            get
            {
                return _Categories;
            }
            set
            {
                _Categories = value;
                OnProp();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public CategoryViewModel()
        {
            LoadCategories();
        }

        public void LoadCategories()
        {
            Categories = servicses.GetCategories();
        }


    }
}

using DevExpress.DirectX.Common.Direct2D;
using inventory.core.Application.Category_usercase;
using inventory.core.Application.item_usercase;
using inventory.core.Models;
using inventory.services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class ItemsViewModel : INotifyPropertyChanged
    {
        private readonly ItemServices itemServicses = new ItemServices(new ItemService());
        private readonly CategoryServices categoryServicses = new CategoryServices(new CategoryService());
        private BindingList<Item>? _items;
        private BindingList<Item>? _filterItems;
        private BindingList<Category>? _categories;

        public BindingList<Item>? Items
        {
            get
            {
                return _items;
            }
            set
            {
                _items = value;
                OnPropertyChanged(nameof(Items));
            }
        }

        public BindingList<Item>? FilterItems
        {
            get
            {
                return _filterItems;
            }
            set
            {
                _filterItems = value;
                OnPropertyChanged(nameof(FilterItems));
            }
        }



        public BindingList<Category>? Categories
        {
            get
            {
                return _categories;
            }
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }

        public ItemsViewModel()
        {
            Load();
        }

        public void Load()
        {
            Items = new BindingList<Item>(itemServicses.GetItems());
            Categories = new BindingList<Category>(categoryServicses.GetCategories());
            FilterItems = Items;
        }

        public void Filter(string? ID)
        {
            if (ID == Guid.Empty.ToString())
            {
                FilterItems = Items;
            }
            else
            {
            FilterItems = new BindingList<Item>(Items?.Where(n => n.CategoryID.ToString() == ID).ToList()?? new());
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


    }
}

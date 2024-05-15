using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class PriceName : INotifyPropertyChanged
    {
        private Guid id;
        private string? name;

        [Key]
        public Guid ID
        {
            get { return id; }
            set
            {
                id = value;
                OnPropertyChanged(nameof(ID));
            }
        }

        public string? Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

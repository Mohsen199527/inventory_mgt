using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class Unit : INotifyPropertyChanged 
    {
        private Guid id;
        private string? name;
        private bool status;
        private bool visability;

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

        public bool Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public bool Visability
        {
            get { return visability; }
            set
            {
                if (visability != value)
                {
                    visability = value;
                }
                OnPropertyChanged(nameof(Visability));
            }
        }

        public ICollection<ItemUnit>? ItemUnits { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

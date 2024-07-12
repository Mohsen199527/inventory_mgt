using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace inventory.core.Models
{
    public class Unit : INotifyPropertyChanged, IEquatable<Unit?>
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

        public override bool Equals(object? obj)
        {
            return Equals(obj as Unit);
        }

        public bool Equals(Unit? other)
        {
            return other is not null &&
                   id.Equals(other.id) &&
                   name == other.name &&
                   status == other.status &&
                   visability == other.visability &&
                   ID.Equals(other.ID) &&
                   Name == other.Name &&
                   Status == other.Status &&
                   Visability == other.Visability &&
                   EqualityComparer<ICollection<ItemUnit>?>.Default.Equals(ItemUnits, other.ItemUnits);
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(ID);
            hash.Add(Name);
            hash.Add(Status);
            hash.Add(Visability);
            hash.Add(ItemUnits);
            return hash.ToHashCode();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public static bool operator ==(Unit? left, Unit? right)
        {
            return EqualityComparer<Unit>.Default.Equals(left, right);
        }

        public static bool operator !=(Unit? left, Unit? right)
        {
            return !(left == right);
        }
    }
}

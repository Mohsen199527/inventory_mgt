using inventory.core.Application.origin_usercase;
using inventory.core.Application.size_usercase;
using inventory.core.Models;
using inventory.services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace inventory_mgt.ViewModels
{
    public class OriginsViewModel : INotifyPropertyChanged
    {
        private readonly OriginServices services = new OriginServices(new OriginService());
        private List<Origin> _origins = new List<Origin>();
        public List<Origin> Origins
        {
            get
            {
                return _origins;
            }
            set
            {
                _origins = value;
                OnProp(nameof(Origins));
            }
        }

        public OriginsViewModel()
        {
            LoadOrigins();
        }

        public void LoadOrigins()
        {
            Origins = services.GetOrigins();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProp([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

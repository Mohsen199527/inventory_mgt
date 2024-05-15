using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.origin_usercase
{
    public interface IRepositoryOrigin
    {
        bool AddOrigin(Origin origin);
        bool DeleteOrigin(Origin origin);
        bool UpdateOrigin(Origin origin);
        Origin? GetOrigin(Guid ID);
        List<Origin> GetOrigins();
    }
}

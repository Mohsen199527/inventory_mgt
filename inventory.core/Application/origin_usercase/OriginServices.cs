using inventory.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory.core.Application.origin_usercase
{
    public class OriginServices : IOriginServices
    {
        private readonly IRepositoryOrigin _repositoryOrigin;

        public OriginServices(IRepositoryOrigin repositoryOrigin)
        {
            _repositoryOrigin = repositoryOrigin;
        }
        public bool AddOrigin(Origin origin)
        {
            return _repositoryOrigin.AddOrigin(origin);
        }

        public bool DeleteOrigin(Origin origin)
        {
            return _repositoryOrigin.DeleteOrigin(origin);
        }

        public Origin? GetOrigin(Guid ID)
        {
            return _repositoryOrigin.GetOrigin(ID);
        }

        public List<Origin> GetOrigins()
        {
            return _repositoryOrigin.GetOrigins();
        }

        public bool UpdateOrigin(Origin origin)
        {
            return _repositoryOrigin.UpdateOrigin(origin);
        }
    }
}

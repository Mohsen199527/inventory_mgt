using inventory.core.Models;

namespace inventory.core.Application.origin_usercase
{
    public interface IOriginServices
    {
        bool AddOrigin(Origin origin);
        bool DeleteOrigin(Origin origin);
        bool UpdateOrigin(Origin origin);
        Origin? GetOrigin(Guid ID);
        List<Origin> GetOrigins();
    }
}

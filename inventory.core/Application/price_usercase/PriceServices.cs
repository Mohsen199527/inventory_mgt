using inventory.core.Models;

namespace inventory.core.Application.price_usercase
{
    public class PriceServices:IPriceServices
    {
        private readonly IRepositoryPrice _repositoryPrice;

        public PriceServices(IRepositoryPrice repositoryPrice)
        {
            _repositoryPrice = repositoryPrice;
        }

        public bool UpdatePrice(Price price)
        {
            return _repositoryPrice.UpdatePrice(price);
        }

        public bool UpdatePrice(IEnumerable<Price> prices)
        {
            return _repositoryPrice.UpdatePrice(prices);
        }
    }
}

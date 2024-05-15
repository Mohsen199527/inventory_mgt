using inventory.core.Models;

namespace inventory.core.Application.size_usercase
{
    public class SizeServices : ISizeServices
    {
        private readonly IRepositorySize _repositorySize;

        public SizeServices(IRepositorySize repositorySize)
        {
            _repositorySize = repositorySize;
        }
        public bool AddSize(ItemSize itemSize)
        {
            return _repositorySize.AddSize(itemSize);
        }

        public bool DeleteSize(ItemSize itemSize)
        {
            return _repositorySize.DeleteSize(itemSize);
        }

        public ItemSize? GetSize(Guid ID)
        {
            return _repositorySize.GetSize(ID);
        }

        public List<ItemSize> GetSizes()
        {
            return _repositorySize.GetSizes();
        }

        public bool UpdateSize(ItemSize itemSize)
        {
            return (_repositorySize.UpdateSize(itemSize));
        }
    }
}

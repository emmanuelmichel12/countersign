using Countersign.Core.Entities;
namespace Countersign.Core.Interfaces;

public interface IAssetRepository
{
    Task<Asset?> GetByIdAsync(Guid id);
    Task<List<Asset>> GetAllAsync();
    Task AddAsync(Asset asset);
}
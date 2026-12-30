using Countersign.Core.Entities;

namespace Countersign.Core.Interfaces;

public interface ISiteRepository
{
    Task<Site?> GetByIdAsync(Guid id);
    Task<List<Site>> GetAllAsync();
    Task AddAsync(Site site);
    //Task UpdateAsync(Site site);
    //Task DeleteAsync(Guid id);
}
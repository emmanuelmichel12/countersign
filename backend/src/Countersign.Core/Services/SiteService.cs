
using Countersign.Core.Interfaces;
using Countersign.Core.Entities;

namespace Countersign.Core.Services;

public class SiteService
{
    private readonly ISiteRepository _sites;

    public SiteService(ISiteRepository sites)
    {
        _sites = sites;
    }

    public async Task<List<Site>> GetAllAsync()
    {
        return await _sites.GetAllAsync();
    }

    public async Task<Site> CreateAsync(string name)
    {
        var site = new Site { Name = name };
        await _sites.AddAsync(site);
        return site;
    }

    public async Task<Site?> GetByIdAsync(Guid id)
    {
        return await _sites.GetByIdAsync(id);
    }
}
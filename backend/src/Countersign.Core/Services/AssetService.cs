using Countersign.Core.Interfaces;
using Countersign.Core.Entities;

namespace Countersign.Core.Services;

public class AssetService
{
    private readonly IAssetRepository _assets;
    private readonly ISiteRepository _sites;

    public AssetService(IAssetRepository assets, ISiteRepository sites)
    {
        _assets = assets;
        _sites = sites;
    }

    public async Task<Asset?> GetByIdAsync(Guid id)
    {
        return await _assets.GetByIdAsync(id);
    }

    public async Task<List<Asset>> GetAllAsync()
    {
        return await _assets.GetAllAsync();
    }

    public async Task<Asset?> CreateAsync(Guid siteId, string serialNumber, string name, string type)
    {
        var site = await _sites.GetByIdAsync(siteId);
        if (site == null)
        {
            return null;
        }

        var asset = new Asset
        {
            SiteId = siteId,
            SerialNumber = serialNumber,
            Name = name,
            Type = type
        };

        await _assets.AddAsync(asset);
        return asset;
    }
}
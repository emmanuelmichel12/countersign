using Countersign.Core.Entities;
using Countersign.Core.Interfaces;
using Countersign.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Countersign.Infrastructure.Repositories;


public class AssetRepository : IAssetRepository
{

    private readonly AppDbContext _context;

    public AssetRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Asset?> GetByIdAsync(Guid id)
    {
        return await _context.Assets.FindAsync(id);
    }

    public async Task<List<Asset>> GetAllAsync()
    {
        return await _context.Assets.ToListAsync();
    }

    public async Task AddAsync(Asset asset)
    {
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
    }

}
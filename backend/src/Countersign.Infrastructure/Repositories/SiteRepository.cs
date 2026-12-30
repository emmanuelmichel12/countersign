using Countersign.Core.Entities;
using Countersign.Core.Interfaces;
using Countersign.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Countersign.Infrastructure.Repositories;

public class SiteRepository : ISiteRepository
{
    private readonly AppDbContext _context;

    public SiteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Site?> GetByIdAsync(Guid id)
    {
        return await _context.Sites.FindAsync(id);
    }

    public async Task<List<Site>> GetAllAsync()
    {
        return await _context.Sites.ToListAsync();
    }

    public async Task AddAsync(Site site)
    {
        await _context.Sites.AddAsync(site);
        await _context.SaveChangesAsync();
    }
}
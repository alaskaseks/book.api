using Microsoft.EntityFrameworkCore;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;
using BookingApi.Infrastructure.Data;

namespace BookingApi.Infrastructure.Repositories;

public class ResourceRepository : IResourceRepository
{
    private readonly DataContext _dataContext;

    public ResourceRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<(List<Resource> Items, int Total)> GetPagedAsync(ResourceFilter filter)
    {
        var query = _dataContext.Resources
            .Include(r => r.Category)
            .AsNoTracking()
            .AsQueryable();

        if (filter.CategoryId != null)
        {
            query = query.Where(r => r.CategoryId == filter.CategoryId);
        }
        if (filter.MinCapacity != null)
        {
            query = query.Where(r => r.Capacity >= filter.MinCapacity);
        }
        if (filter.IsActive != null)
        {
            query = query.Where(r => r.IsActive == filter.IsActive);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(r =>
                r.Name.ToLower().Contains(search) ||
                (r.Description != null && r.Description.ToLower().Contains(search)));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(r => r.Name)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task<Resource?> GetByIdAsync(Guid id)
    {
        return _dataContext.Resources.Include(r => r.Category).FirstOrDefaultAsync(r => r.Id == id);
    }

    public Task<bool> HasBookingsAsync(Guid id)
    {
        return _dataContext.Bookings.AnyAsync(b => b.ResourceId == id);
    }

    public async Task AddAsync(Resource resource)
    {
        await _dataContext.Resources.AddAsync(resource);
    }

    public void Remove(Resource resource)
    {
        _dataContext.Resources.Remove(resource);
    }

    public Task SaveChangesAsync()
    {
        return _dataContext.SaveChangesAsync();
    }
}

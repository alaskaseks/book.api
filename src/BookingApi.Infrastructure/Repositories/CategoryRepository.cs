using Microsoft.EntityFrameworkCore;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;
using BookingApi.Infrastructure.Data;

namespace BookingApi.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DataContext _dataContext;

    public CategoryRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<(List<ResourceCategory> Items, int Total)> GetPagedAsync(CategoryFilter filter)
    {
        var query = _dataContext.Categories.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(search));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task<ResourceCategory?> GetByIdAsync(Guid id)
    {
        return _dataContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NameExistsAsync(string name, Guid? excludeId = null)
    {
        return _dataContext.Categories.AnyAsync(c =>
            c.Name.ToLower() == name.ToLower() && (excludeId == null || c.Id != excludeId));
    }

    public Task<bool> HasResourcesAsync(Guid id)
    {
        return _dataContext.Resources.AnyAsync(r => r.CategoryId == id);
    }

    public async Task AddAsync(ResourceCategory category)
    {
        await _dataContext.Categories.AddAsync(category);
    }

    public void Remove(ResourceCategory category)
    {
        _dataContext.Categories.Remove(category);
    }

    public Task SaveChangesAsync()
    {
        return _dataContext.SaveChangesAsync();
    }
}

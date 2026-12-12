using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;

namespace BookingApi.Domain.Interfaces;

public interface ICategoryRepository
{
    Task<(List<ResourceCategory> Items, int Total)> GetPagedAsync(CategoryFilter filter);
    Task<ResourceCategory?> GetByIdAsync(Guid id);
    Task<bool> NameExistsAsync(string name, Guid? excludeId = null);
    Task<bool> HasResourcesAsync(Guid id);
    Task AddAsync(ResourceCategory category);
    void Remove(ResourceCategory category);
    Task SaveChangesAsync();
}

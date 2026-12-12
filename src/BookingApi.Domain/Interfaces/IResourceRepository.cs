using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;

namespace BookingApi.Domain.Interfaces;

public interface IResourceRepository
{
    Task<(List<Resource> Items, int Total)> GetPagedAsync(ResourceFilter filter);
    Task<Resource?> GetByIdAsync(Guid id);
    Task<bool> HasBookingsAsync(Guid id);
    Task AddAsync(Resource resource);
    void Remove(Resource resource);
    Task SaveChangesAsync();
}

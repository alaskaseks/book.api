using BookingApi.Domain.Entity;
using BookingApi.Domain.Filters;

namespace BookingApi.Domain.Interfaces;

public interface IBookingRepository
{
    Task<(List<Booking> Items, int Total)> GetPagedAsync(BookingFilter filter);
    Task<Booking?> GetByIdAsync(Guid id);
    Task<bool> HasOverlapAsync(Guid resourceId, DateTime start, DateTime end);
    Task AddAsync(Booking booking);
    Task SaveChangesAsync();
}

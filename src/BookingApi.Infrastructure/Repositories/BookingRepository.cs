using Microsoft.EntityFrameworkCore;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Enums;
using BookingApi.Domain.Extensions;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;
using BookingApi.Infrastructure.Data;

namespace BookingApi.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly DataContext _dataContext;

    public BookingRepository(DataContext dataContext)
    {
        _dataContext = dataContext;
    }

    public async Task<(List<Booking> Items, int Total)> GetPagedAsync(BookingFilter filter)
    {
        var query = _dataContext.Bookings
            .Include(b => b.Resource)
            .Include(b => b.User)
            .AsNoTracking()
            .AsQueryable();

        if (filter.ResourceId != null)
        {
            query = query.Where(b => b.ResourceId == filter.ResourceId);
        }
        if (filter.UserId != null)
        {
            query = query.Where(b => b.UserId == filter.UserId);
        }
        if (filter.Status != null)
        {
            query = query.Where(b => b.Status == filter.Status);
        }
        if (filter.From != null)
        {
            var from = filter.From.Value.ToUtc();
            query = query.Where(b => b.EndTime > from);
        }
        if (filter.To != null)
        {
            var to = filter.To.Value.ToUtc();
            query = query.Where(b => b.StartTime < to);
        }
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            query = query.Where(b =>
                b.Resource.Name.ToLower().Contains(search) ||
                (b.Comment != null && b.Comment.ToLower().Contains(search)));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(b => b.StartTime)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, total);
    }

    public Task<Booking?> GetByIdAsync(Guid id)
    {
        return _dataContext.Bookings
            .Include(b => b.Resource)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public Task<bool> HasOverlapAsync(Guid resourceId, DateTime start, DateTime end)
    {
        return _dataContext.Bookings.AnyAsync(b =>
            b.ResourceId == resourceId &&
            b.Status == BookingStatus.Confirmed &&
            b.StartTime < end &&
            b.EndTime > start);
    }

    public async Task AddAsync(Booking booking)
    {
        await _dataContext.Bookings.AddAsync(booking);
    }

    public Task SaveChangesAsync()
    {
        return _dataContext.SaveChangesAsync();
    }
}

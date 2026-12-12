using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Bookings;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Services.Bookings;

public interface IBookingService
{
    Task<PagedResult<BookingDto>> GetPagedAsync(Guid userId, bool isAdmin, BookingFilter filter);
    Task<BookingDto> GetByIdAsync(Guid id, Guid userId, bool isAdmin);
    Task<BookingDto> CreateAsync(Guid userId, CreateBookingRequest request);
    Task<BookingDto> CancelAsync(Guid id, Guid userId, bool isAdmin);
}

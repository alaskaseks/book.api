using System.Net;
using AutoMapper;
using BookingApi.Application.DTO;
using BookingApi.Application.DTO.Bookings;
using BookingApi.Application.Services.Email;
using BookingApi.Domain.Entity;
using BookingApi.Domain.Enums;
using BookingApi.Domain.Exceptions;
using BookingApi.Domain.Extensions;
using BookingApi.Domain.Filters;
using BookingApi.Domain.Interfaces;

namespace BookingApi.Application.Services.Bookings;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public BookingService(IBookingRepository bookingRepository, IResourceRepository resourceRepository, IUserRepository userRepository, IEmailService emailService, IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _resourceRepository = resourceRepository;
        _userRepository = userRepository;
        _emailService = emailService;
        _mapper = mapper;
    }

    public async Task<PagedResult<BookingDto>> GetPagedAsync(Guid userId, bool isAdmin, BookingFilter filter)
    {
        if (!isAdmin)
        {
            filter.UserId = userId;
        }
        var (items, total) = await _bookingRepository.GetPagedAsync(filter);
        return new PagedResult<BookingDto>
        {
            Items = _mapper.Map<List<BookingDto>>(items),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = total
        };
    }

    public async Task<BookingDto> GetByIdAsync(Guid id, Guid userId, bool isAdmin)
    {
        return _mapper.Map<BookingDto>(await FindAllowedAsync(id, userId, isAdmin));
    }

    public async Task<BookingDto> CreateAsync(Guid userId, CreateBookingRequest request)
    {
        var resource = await _resourceRepository.GetByIdAsync(request.ResourceId)
            ?? throw new NotFoundException($"Resource {request.ResourceId} not found.");
        if (!resource.IsActive)
        {
            throw new ConflictException("Resource is not available for booking.");
        }

        var start = request.StartTime.ToUtc();
        var end = request.EndTime.ToUtc();

        if (await _bookingRepository.HasOverlapAsync(request.ResourceId, start, end))
        {
            throw new ConflictException("This time slot is already booked.");
        }

        var booking = new Booking
        {
            ResourceId = request.ResourceId,
            UserId = userId,
            StartTime = start,
            EndTime = end,
            Comment = request.Comment?.Trim(),
            Status = BookingStatus.Confirmed
        };
        await _bookingRepository.AddAsync(booking);
        await _bookingRepository.SaveChangesAsync();

        var user = await _userRepository.GetByIdAsync(userId);
        if (user != null)
        {
            await _emailService.SendEmailAsync(
                user.Email,
                "Booking confirmed",
                $"<p>{WebUtility.HtmlEncode(resource.Name)}: {start:u} - {end:u} (UTC)</p>");
        }

        var created = await _bookingRepository.GetByIdAsync(booking.Id);
        return _mapper.Map<BookingDto>(created);
    }

    public async Task<BookingDto> CancelAsync(Guid id, Guid userId, bool isAdmin)
    {
        var booking = await FindAllowedAsync(id, userId, isAdmin);
        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new ConflictException("Booking is already cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        await _bookingRepository.SaveChangesAsync();

        await _emailService.SendEmailAsync(
            booking.User.Email,
            "Booking cancelled",
            $"<p>Your booking of {WebUtility.HtmlEncode(booking.Resource.Name)} ({booking.StartTime:u}) was cancelled.</p>");

        return _mapper.Map<BookingDto>(booking);
    }

    private async Task<Booking> FindAllowedAsync(Guid id, Guid userId, bool isAdmin)
    {
        var booking = await _bookingRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Booking {id} not found.");
        if (!isAdmin && booking.UserId != userId)
        {
            throw new ForbiddenException("You can access only your own bookings.");
        }
        return booking;
    }
}

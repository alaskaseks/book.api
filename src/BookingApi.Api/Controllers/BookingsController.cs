using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookingApi.Api.Extensions;
using BookingApi.Application.DTO.Bookings;
using BookingApi.Application.Services.Bookings;
using BookingApi.Domain.Filters;

namespace BookingApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ApiControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBookings([FromQuery] BookingFilter filter)
        {
            var result = await _bookingService.GetPagedAsync(User.GetUserId(), User.IsAdmin(), filter);
            return Respond(StatusCodes.Status200OK, "Ok", result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBooking(Guid id)
        {
            var result = await _bookingService.GetByIdAsync(id, User.GetUserId(), User.IsAdmin());
            return Respond(StatusCodes.Status200OK, "Ok", result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest model)
        {
            var result = await _bookingService.CreateAsync(User.GetUserId(), model);
            return Respond(StatusCodes.Status201Created, "Created", result);
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> CancelBooking(Guid id)
        {
            var result = await _bookingService.CancelAsync(id, User.GetUserId(), User.IsAdmin());
            return Respond(StatusCodes.Status200OK, "Cancelled", result);
        }
    }
}

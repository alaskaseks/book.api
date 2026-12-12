using FluentValidation;
using BookingApi.Application.DTO.Bookings;
using BookingApi.Domain.Extensions;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Validators;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
    public CreateBookingRequestValidator()
    {
        RuleFor(x => x.ResourceId).NotEmpty();
        RuleFor(x => x.StartTime)
            .Must(t => t.ToUtc() > DateTime.UtcNow)
            .WithMessage("Start time must be in the future.");
        RuleFor(x => x.EndTime)
            .Must((r, end) => end.ToUtc() > r.StartTime.ToUtc())
            .WithMessage("End time must be after start time.");
        RuleFor(x => x)
            .Must(r => r.EndTime.ToUtc() - r.StartTime.ToUtc() <= TimeSpan.FromHours(8))
            .WithName("Duration")
            .WithMessage("Booking cannot be longer than 8 hours.");
        RuleFor(x => x.Comment).MaximumLength(500);
    }
}

public class BookingFilterValidator : AbstractValidator<BookingFilter>
{
    public BookingFilterValidator()
    {
        this.AddPagingRules();
        RuleFor(x => x)
            .Must(x => x.To!.Value > x.From!.Value)
            .WithName("To")
            .WithMessage("To must be later than From.")
            .When(x => x.From != null && x.To != null);
    }
}

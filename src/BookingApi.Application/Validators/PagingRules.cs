using FluentValidation;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Validators;

public static class PagingRules
{
    public static void AddPagingRules<T>(this AbstractValidator<T> validator) where T : PageQuery
    {
        validator.RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        validator.RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

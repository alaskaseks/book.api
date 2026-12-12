using FluentValidation;
using BookingApi.Application.DTO.Resources;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Validators;

public class ResourceRequestValidator : AbstractValidator<ResourceRequest>
{
    public ResourceRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public class ResourceFilterValidator : AbstractValidator<ResourceFilter>
{
    public ResourceFilterValidator()
    {
        this.AddPagingRules();
        RuleFor(x => x.MinCapacity).GreaterThan(0).When(x => x.MinCapacity != null);
    }
}

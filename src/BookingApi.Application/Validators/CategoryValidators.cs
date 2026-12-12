using FluentValidation;
using BookingApi.Application.DTO.Categories;
using BookingApi.Domain.Filters;

namespace BookingApi.Application.Validators;

public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    public CategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public class CategoryFilterValidator : AbstractValidator<CategoryFilter>
{
    public CategoryFilterValidator()
    {
        this.AddPagingRules();
    }
}

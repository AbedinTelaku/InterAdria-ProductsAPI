using FluentValidation;
using InterAdria.API.DTOs.Commands;

namespace InterAdria.API.Validators;

public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductValidator()
    {
        When(x => x.Name != null, () =>
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name cannot be empty")
                .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");
        });

        When(x => x.Category != null, () =>
        {
            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("Category cannot be empty")
                .MaximumLength(100).WithMessage("Category cannot exceed 100 characters");
        });

        When(x => x.Price.HasValue, () =>
        {
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        });

        When(x => x.StockQuantity.HasValue, () =>
        {
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative");
        });
    }
}

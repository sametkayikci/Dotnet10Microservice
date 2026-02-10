namespace Order.API.Validation;

public sealed class CheckoutOrderDtoValidator : AbstractValidator<CheckoutOrderDto>
{
    public CheckoutOrderDtoValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("{UserName} is required.")
            .NotNull()
            .MaximumLength(50).WithMessage("{UserName} must not exceed 50 characters.");

        RuleFor(x => x.TotalPrice)
            .NotEmpty().WithMessage("{TotalPrice} is required.")
            .GreaterThan(0).WithMessage("{TotalPrice} should be greater than zero.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("{ProductId} is required.")
            .GreaterThan(0).WithMessage("{ProductId} should be greater than zero.");

        RuleFor(x => x.Quantity)
            .NotEmpty().WithMessage("{Quantity} is required.")
            .GreaterThan(0).WithMessage("{Quantity} should be greater than zero.");
    }
}
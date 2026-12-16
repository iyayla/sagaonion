using FluentValidation;
using SagaOnion.Order.Application.DTOs;

namespace SagaOnion.Order.Application.UseCases.Orders.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Address)
            .NotNull().WithMessage("{PropertyName} is required")
            .SetValidator(new AddressDtoValidator());

        RuleFor(x => x.OrderItems)
            .NotEmpty().WithMessage("{PropertyName} must contain at least one order item");

        RuleForEach(x => x.OrderItems)
            .SetValidator(new OrderItemDtoValidator());

        RuleFor(x => x.Payment).NotNull().WithMessage("{PropertyName} is required")
            .SetValidator(new PaymentDtoValidator());
    }
}

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.Line)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.District)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");
    }
}

public class OrderItemDtoValidator : AbstractValidator<OrderItemDto>
{
    public OrderItemDtoValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.Count)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty")
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("{PropertyName} must be greater than zero");
    }
}

public class PaymentDtoValidator : AbstractValidator<PaymentDto>
{
    public PaymentDtoValidator()
    {
        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.CardName)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.CVV)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.Expiration)
            .NotEmpty().WithMessage("{PropertyName} cannot be empty");

        RuleFor(x => x.Expiration)
            .NotEmpty().WithMessage("{PropertyName} must be greater than zero");
    }
}




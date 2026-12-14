using BusinessLogicLayer.DTOs;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class OrderAddRequestValidator : AbstractValidator<OrderAddRequest>
{
    public OrderAddRequestValidator(IValidator<OrderItemAddRequest> itemValidator)
    {
        RuleFor(x => x.UserID).NotEmpty().WithMessage("El UserID es obligatorio.");
        RuleFor(x => x.OrderDate).NotEmpty().WithMessage("La fecha del pedido es obligatoria.");
        RuleFor(x => x.OrderItems).NotEmpty().WithMessage("El pedido debe tener al menos un producto.");
        RuleForEach(x => x.OrderItems).NotNull().SetValidator(itemValidator);
    }
}

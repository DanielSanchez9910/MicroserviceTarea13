using BusinessLogicLayer.DTOs;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class OrderUpdateRequestValidator : AbstractValidator<OrderUpdateRequest>
{
    public OrderUpdateRequestValidator(IValidator<OrderItemUpdateRequest> itemValidator)
    {
        RuleFor(x => x.OrderID).NotEmpty().WithMessage("El OrderID es obligatorio.");
        RuleFor(x => x.UserID).NotEmpty().WithMessage("El UserID es obligatorio.");
        RuleFor(x => x.OrderDate).NotEmpty().WithMessage("La fecha del pedido es obligatoria.");
        RuleFor(x => x.OrderItems).NotEmpty().WithMessage("El pedido debe tener al menos un producto.");
        RuleForEach(x => x.OrderItems).NotNull().SetValidator(itemValidator);
    }
}

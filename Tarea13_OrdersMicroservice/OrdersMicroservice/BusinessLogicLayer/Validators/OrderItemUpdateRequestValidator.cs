using BusinessLogicLayer.DTOs;
using FluentValidation;

namespace BusinessLogicLayer.Validators;

public class OrderItemUpdateRequestValidator : AbstractValidator<OrderItemUpdateRequest>
{
    public OrderItemUpdateRequestValidator()
    {
        RuleFor(x => x.ProductID).NotEmpty().WithMessage("El ProductID es obligatorio.");
        RuleFor(x => x.UnitPrice).GreaterThan(0).WithMessage("El precio debe ser mayor que cero.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");
    }
}

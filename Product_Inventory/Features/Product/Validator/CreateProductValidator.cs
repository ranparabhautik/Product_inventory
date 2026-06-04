using FluentValidation;
using Product_Inventory.Features.Product.Command;

namespace Product_Inventory.Features.Product.Validator;

public class CreateProductValidator:AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Total_Stock).GreaterThan(0);
    }
}

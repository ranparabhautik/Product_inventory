using FluentValidation;
using Product_Inventory.Features.Product.Command;

namespace Product_Inventory.Features.Product.Validator;

public class UpdateProductValidator:AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x=> x.ProductId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x=> x.Price).GreaterThan(0);
        RuleFor(x=> x.TotalStock).GreaterThanOrEqualTo(0);
    }
}

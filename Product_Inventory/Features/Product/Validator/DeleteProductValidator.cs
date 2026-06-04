using FluentValidation;
using Product_Inventory.Features.Product.Command;
using Product_Inventory.Models.Entities;

namespace Product_Inventory.Features.Product.Validator;

public class DeleteProductValidator:AbstractValidator<DeleteProductCommand>
{
    public DeleteProductValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("Invalid Product Id.");
    }
}

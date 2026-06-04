using MediatR;

namespace Product_Inventory.Features.Product.Command;

public class DeleteProductCommand:IRequest<bool>
{
    public int ProductId { get; set; }

}


using MediatR;

namespace Product_Inventory.Features.Product.Command;

public class UpdateProductCommand:IRequest<bool>
{
    public int ProductId { get; set; }

    public string Name { get; set; }

    public int Price { get; set; }

    public int TotalStock { get; set; }
}

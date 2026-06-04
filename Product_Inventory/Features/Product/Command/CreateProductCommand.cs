using MediatR;

namespace Product_Inventory.Features.Product.Command;

public class CreateProductCommand:IRequest<int>
{
    public string Name { get; set; }
    public int Price { get; set; }
    public int Total_Stock { get; set; }
}

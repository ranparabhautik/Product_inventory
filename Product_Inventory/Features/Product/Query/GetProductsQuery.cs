using MediatR;
using Product_Inventory.Models.DTOs;

namespace Product_Inventory.Features.Product.Query;

public class GetProductsQuery:IRequest<IEnumerable<ProductDTO>>
{

}

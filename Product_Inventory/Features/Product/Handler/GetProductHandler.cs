using AutoMapper;
using MediatR;
using Product_Inventory.Features.Product.Query;
using Product_Inventory.Models.DTOs;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Features.Product.Handler;

public class GetProductHandler(IProductRepository prodrepo, IMapper mapper) : IRequestHandler<GetProductsQuery, IEnumerable<ProductDTO>>
{
    public async Task<IEnumerable<ProductDTO>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await prodrepo.GetAllAsync();
        return mapper.Map<IEnumerable<ProductDTO>>(products);
    }
}

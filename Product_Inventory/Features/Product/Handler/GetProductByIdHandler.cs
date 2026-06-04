using AutoMapper;
using MediatR;
using Product_Inventory.Features.Product.Query;
using Product_Inventory.Models.DTOs;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Features.Product.Handler;

public class GetProductByIdHandler (IProductRepository prodrepo, IMapper mapper) : IRequestHandler<GetProductsByIdQuery, ProductDTO>
{
    public async Task<ProductDTO> Handle(GetProductsByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await prodrepo.GetById(request.ProductId);
        return mapper.Map<ProductDTO>(product);
    }
}

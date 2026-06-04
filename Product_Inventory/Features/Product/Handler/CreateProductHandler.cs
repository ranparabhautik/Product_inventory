using AutoMapper;
using MediatR;
using Product_Inventory.Features.Product.Command;
using Product_Inventory.Repository.Interface;
using Product_Inventory.Models.Entities;

namespace Product_Inventory.Features.Product.Handler;

public class CreateProductHandler(IProductRepository prodrepo, IMapper mapper) : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = mapper.Map<Models.Entities.Product>(request);
        await prodrepo.AddAsync(product);
        return product.Id;
    }
}

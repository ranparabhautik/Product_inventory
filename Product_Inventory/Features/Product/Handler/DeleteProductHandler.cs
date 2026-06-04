using AutoMapper;
using MediatR;
using Product_Inventory.Features.Product.Command;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Features.Product.Handler;

public class DeleteProductHandler(IProductRepository prodrepo, IMapper mapper) : IRequestHandler<DeleteProductCommand, bool>
{
    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await prodrepo.GetById(request.ProductId);
        if (product is null)
        {
            throw new Exception("Product not found.");
        }
        await prodrepo.DeleteAsync(product);
        return true;
    }
}

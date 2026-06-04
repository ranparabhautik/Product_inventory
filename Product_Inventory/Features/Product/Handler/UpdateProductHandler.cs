using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Product_Inventory.Features.Product.Command;
using Product_Inventory.Models.DTOs;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Features.Product.Handler;

public class UpdateProductHandler(IProductRepository prodrepo, IMapper mapper) : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = prodrepo.GetById(request.ProductId);
        if (product == null)
        {
            throw new Exception("Product not found");
        }
        var prod = mapper.Map<Models.Entities.Product>(product);
        await prodrepo.UpdateAsync(prod);
        return true;
    }
}

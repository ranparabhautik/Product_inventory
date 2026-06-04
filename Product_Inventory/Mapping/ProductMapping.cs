using AutoMapper;
using Product_Inventory.Features.Product.Command;
using Product_Inventory.Models.DTOs;
using Product_Inventory.Models.Entities;

namespace Product_Inventory.Mapping;

public class ProductMapping:Profile
{
    public ProductMapping()
    {
        CreateMap<Product,ProductDTO>().ReverseMap();
        CreateMap<CreateProductCommand,Product>().ReverseMap();
    }
}

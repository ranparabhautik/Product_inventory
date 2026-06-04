using Product_Inventory.Models.Entities;

namespace Product_Inventory.Repository.Interface;

public interface IProductRepository:IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetAvailableProductsAsync();
}

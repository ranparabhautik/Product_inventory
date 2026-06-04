using Microsoft.EntityFrameworkCore;
using Product_Inventory.Data;
using Product_Inventory.Models.Entities;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Repository.Implementation;

public class ProductRepository(AppDbContext context) : GenericRepository<Product>(context), IProductRepository
{
    public async Task<IEnumerable<Product>> GetAvailableProductsAsync()
    {
        return await _dbset.Where(x => (x.Total_Product - x.Reserved_Product) > 0).ToListAsync();
    }
}

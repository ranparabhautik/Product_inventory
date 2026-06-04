using Product_Inventory.Models.Entities;

namespace Product_Inventory.Repository.Interface;

public interface IGenericRepository<T> where T : BaseEntitiy
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetById(int id);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

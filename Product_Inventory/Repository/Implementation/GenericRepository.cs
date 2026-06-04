using Microsoft.EntityFrameworkCore;
using Product_Inventory.Data;
using Product_Inventory.Models.Entities;
using Product_Inventory.Repository.Interface;

namespace Product_Inventory.Repository.Implementation;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntitiy
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbset;
    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbset = _context.Set<T>();
    }
    public async Task AddAsync(T entity)
    {
        await _dbset.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        _dbset.Remove(entity);
        await _context.SaveChangesAsync();
        
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbset.ToListAsync();
    }

    public async Task<T?> GetById(int id)
    {
        return await _dbset.FindAsync(id);
    }

    public async Task UpdateAsync(T entity)
    {
        _dbset.Update(entity);
        await _context.SaveChangesAsync();
    }
}

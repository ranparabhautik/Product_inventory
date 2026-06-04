using Microsoft.EntityFrameworkCore;
using Product_Inventory.Data;
using Product_Inventory.Models.Entities;
using Product_Inventory.Repository.Interface;
using Product_Inventory.States.ConcreteStates;

namespace Product_Inventory.Repository.Implementation;

public class ReservationRepository(AppDbContext context) : GenericRepository<Reservation>(context), IReservationRepository
{
    
    public async Task<IEnumerable<Reservation?>> GetActiveReservationAsync(Guid ReservationID)
    {
        return await _dbset.Where(x => x.CurrentState == "Active").ToListAsync();
    }

    public async Task<Reservation?> GetByReservationNumber(Guid ReservationId)
    {
        return await _dbset.Include(x => x.Product).FirstOrDefaultAsync(x => x.ReservationId == ReservationId);
    }

    public async Task<IEnumerable<Reservation?>> GetExpiredReservation()
    {
        return await _dbset.Where(x=> x.ExpiresAt <= DateTime.UtcNow && x.CurrentState == "Active").ToListAsync();
    }
}

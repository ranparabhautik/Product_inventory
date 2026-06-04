using Product_Inventory.Models.Entities;

namespace Product_Inventory.Repository.Interface;

public interface IReservationRepository
{
    Task<Reservation?> GetByReservationNumber(Guid ReservationId);
    Task<IEnumerable<Reservation?>> GetActiveReservationAsync(Guid ReservationID);
    Task<IEnumerable<Reservation?>> GetExpiredReservation();
}

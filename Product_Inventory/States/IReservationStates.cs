using Product_Inventory.Models.Entities;

namespace Product_Inventory.States;

public interface IReservationStates
{
    string State {  get; }
    void ConfirmReservation(ReservationContext context);
    void CancelReservation(ReservationContext context);
    void ExpireReservation(ReservationContext context);
}

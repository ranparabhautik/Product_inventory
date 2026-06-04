namespace Product_Inventory.States.ConcreteStates;

public class ExpiredReservationState : IReservationStates
{
    public string State => "Expired";

    public void CancelReservation(ReservationContext context)
    {
        Console.WriteLine("Expired reservation cannot be cancelled.");
    }

    public void ConfirmReservation(ReservationContext context)
    {
        Console.WriteLine("Expired reservation cannot be paid.");
    }

    public void ExpireReservation(ReservationContext context)
    {
        Console.WriteLine("Reservation already expired.");
    }
}

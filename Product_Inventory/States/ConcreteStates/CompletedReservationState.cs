namespace Product_Inventory.States.ConcreteStates;

public class CompletedReservationState : IReservationStates
{
    public string State => "Completed";

    public void CancelReservation(ReservationContext context)
    {
        Console.WriteLine("Completed reservation cannot be cancelled.");
    }

    public void ConfirmReservation(ReservationContext context)
    {
        Console.WriteLine("Reservation already completed.");
    }

    public void ExpireReservation(ReservationContext context)
    {
        Console.WriteLine("Completed reservation cannot expire.");
    }
}

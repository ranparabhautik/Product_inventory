namespace Product_Inventory.States.ConcreteStates;

public class CancelReservationState : IReservationStates
{
    public string State => "Cancelled";

    public void CancelReservation(ReservationContext context)
    {
        Console.WriteLine("Reservation already cancelled.");
    }

    public void ConfirmReservation(ReservationContext context)
    {
        Console.WriteLine("Cancelled reservation cannot be paid.");
    }

    public void ExpireReservation(ReservationContext context)
    {
        Console.WriteLine("Cancelled reservation cannot expire.");
    }
}

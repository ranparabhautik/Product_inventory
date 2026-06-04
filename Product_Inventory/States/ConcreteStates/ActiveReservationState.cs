namespace Product_Inventory.States.ConcreteStates;

public class ActiveReservationState : IReservationStates
{

    public string State => "Active";

    public void CancelReservation(ReservationContext context)
    {
        Console.WriteLine("Reservation Cancelled");
        context.SetState(new CancelReservationState());
    }

    public void ConfirmReservation(ReservationContext context)
    {
        Console.WriteLine("Payment Completed Succesfully");
        context.SetState(new CompletedReservationState());
    }

    public void ExpireReservation(ReservationContext context)
    {
        Console.WriteLine("Reservation Expired");
        context.SetState(new ExpiredReservationState());
    }
}

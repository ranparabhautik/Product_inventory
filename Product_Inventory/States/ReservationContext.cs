using Product_Inventory.States.ConcreteStates;

namespace Product_Inventory.States;

public class ReservationContext
{
    private IReservationStates _currentstate;
    public ReservationContext(IReservationStates state)
    {
        _currentstate = state;
        Console.WriteLine($"Initial State : {_currentstate.GetType().Name}");
    }
    public void SetState(IReservationStates state)
    {
        _currentstate = state;
        Console.WriteLine($"STATE CHANGED TO : {state.State}");
    }
    public string CurrentState => _currentstate.State;

    public void ConfirmReservation()
    {
        _currentstate.ConfirmReservation(this);
    }
    public void CancelReservation()
    {
        _currentstate.CancelReservation(this);
    }
    public void ExpireReservation()
    {
        _currentstate.ExpireReservation(this);
    }
}

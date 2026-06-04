namespace Product_Inventory.Models.Entities;

public class Orders : BaseEntitiy
{
    public Guid OrderId { get; set; }
    public Guid ReservationId { get; set; }
    public int Amount { get; set; }
}

namespace Product_Inventory.Models.Entities;

public class Reservation:BaseEntitiy
{
    public Guid ReservationId { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public DateTime ExpiresAt { get; set; }
    public string CurrentState { get; set; } = string.Empty;

}

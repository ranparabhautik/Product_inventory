namespace Product_Inventory.Models.Entities;

public class BaseEntitiy
{
    public int Id { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public bool IsDeleted { get; set; } = false;
}

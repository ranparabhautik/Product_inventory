namespace Product_Inventory.Models.DTOs;

public class ProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Price { get; set; }
    public int TotalStock { get; set; }
    public int ReservedStock { get; set; }
    public int AvailableStock
    {
        get{return TotalStock - ReservedStock;}
    }
}

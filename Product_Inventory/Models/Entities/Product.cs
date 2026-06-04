namespace Product_Inventory.Models.Entities;

public class Product:BaseEntitiy
{
    public string Name { get; set; }
    public int Price { get; set; }
    public int Total_Product { get; set; }
    public int Reserved_Product { get; set; }
}

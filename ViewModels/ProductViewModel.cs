namespace PennyEcommerce.ViewModels;

public class ProductViewModel
{
    public int Id { get; set; }
    public string SKU { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }

}

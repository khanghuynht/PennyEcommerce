using System.ComponentModel.DataAnnotations;

namespace PennyEcommerce.ViewModels;

public class CreateProductViewModel
{
    [Required]
    public string ProductName { get; set; } = null!;
    [Required]
    public string SKU { get; set; } = null!;
    public decimal Price { get; set; } = 0;
    public int StockQuantity { get; set; } = 0;
    public string? Description { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace PennyEcommerce.ViewModels;

public class UpdateProductViewModel
{
    [Required]
    public int Id { get; set; }
    public string? ProductName { get; set; }
    public string? SKU { get; set; } = null!;
    public decimal? Price { get; set; } 
    public int? StockQuantity { get; set; } 
    public string? Description { get; set; }
}
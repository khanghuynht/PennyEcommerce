using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PennyEcommerce.Models
{
    public class Product
    {
        public int Id { get; set; }

        [MaxLength(255)]

        public required string ProductName { get; set; } = null!;

        [MaxLength(50)]
        public required string SKU { get; set; } = null!;

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string? Description { get; set; }

    }
}
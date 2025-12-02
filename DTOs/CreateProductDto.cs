using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs;

public class CreateProductDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string Category { get; set; } = string.Empty;
    [Required] [Range(0.01, double.MaxValue)] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int StockQuantity { get; set; } = 0;
}
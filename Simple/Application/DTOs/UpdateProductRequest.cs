using System.ComponentModel.DataAnnotations;

namespace Simple.Application.DTOs;

public class UpdateProductRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public bool IsValid()
    {
        return !string.IsNullOrEmpty(Name) && Price > 0 && CategoryId > 0;
    }
}

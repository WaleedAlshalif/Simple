using System.ComponentModel.DataAnnotations;

namespace Simple.Application.DTOs;

public class CreateProductRequest
{
    [Required]
    [StringLength(100)]
    public String Name { get; set; } = String.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Required]
    public int CategoryId { get; set; }

    public bool IsVaild()
    {
        return !String.IsNullOrEmpty(Name) && Price >0 && CategoryId > 0;
    }
}

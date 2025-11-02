using System.ComponentModel.DataAnnotations;

namespace Simple.Domain.Entities;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }
        public Category? Category { get; set; }
}

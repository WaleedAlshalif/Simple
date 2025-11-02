using System.ComponentModel.DataAnnotations;

namespace Simple.Application.DTOs;

public class CreateCategoryRequest
{
    [Required]
    [StringLength(50)]
    public String Name { get; set; }= String.Empty;

    public bool IsVaild()
    { 
        return !String.IsNullOrEmpty(Name);
    }
}

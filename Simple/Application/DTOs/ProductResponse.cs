namespace Simple.Application.DTOs;

public class ProductResponse
{
    public int Id { get; set; }

    public string Name { get; set; }= String.Empty;

    public decimal Price { get; set; }

    public string CatergoryName  { get; set; } = String.Empty;
}

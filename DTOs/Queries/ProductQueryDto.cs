namespace InterAdria.API.DTOs.Queries;

public class ProductQueryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool InStock { get; set; }
    public DateTime CreatedAt { get; set; }
}

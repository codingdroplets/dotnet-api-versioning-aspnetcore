namespace ApiVersioningDemo.Models;

/// <summary>
/// Product model for API v1 — basic fields only.
/// </summary>
public class ProductV1
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

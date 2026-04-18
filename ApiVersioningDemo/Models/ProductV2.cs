namespace ApiVersioningDemo.Models;

/// <summary>
/// Product model for API v2 — extended with Category and Stock.
/// </summary>
public class ProductV2
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>Category added in v2.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Stock quantity added in v2.</summary>
    public int Stock { get; set; }
}

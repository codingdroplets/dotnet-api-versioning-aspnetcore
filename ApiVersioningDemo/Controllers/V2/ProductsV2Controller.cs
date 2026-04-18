using Asp.Versioning;
using ApiVersioningDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersioningDemo.Controllers.V2;

/// <summary>
/// Products controller — API v2.
/// Extends v1 with Category and Stock fields, plus a category-filter endpoint.
/// </summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private static readonly List<ProductV2> _products =
    [
        new ProductV2 { Id = 1, Name = "Widget Pro",    Price = 19.99m, Category = "Tools",       Stock = 150 },
        new ProductV2 { Id = 2, Name = "Gadget Ultra",  Price = 49.99m, Category = "Electronics", Stock = 42  },
        new ProductV2 { Id = 3, Name = "Doohickey Max", Price = 9.99m,  Category = "Tools",       Stock = 310 },
        new ProductV2 { Id = 4, Name = "Nano Sensor",   Price = 74.99m, Category = "Electronics", Stock = 28  },
    ];

    /// <summary>
    /// Returns all products (v2 — includes Category and Stock).
    /// Optionally filter by category.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductV2>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ProductV2>> GetAll([FromQuery] string? category = null)
    {
        var result = string.IsNullOrWhiteSpace(category)
            ? _products
            : _products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        return Ok(result);
    }

    /// <summary>
    /// Returns a single product by ID (v2).
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductV2), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductV2> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>
    /// Returns all distinct product categories (v2 only).
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetCategories()
        => Ok(_products.Select(p => p.Category).Distinct().OrderBy(c => c));
}

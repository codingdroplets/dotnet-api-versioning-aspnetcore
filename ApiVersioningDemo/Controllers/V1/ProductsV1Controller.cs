using Asp.Versioning;
using ApiVersioningDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiVersioningDemo.Controllers.V1;

/// <summary>
/// Products controller — API v1.
/// Returns a simple list of products with Id, Name, and Price.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private static readonly List<ProductV1> _products =
    [
        new ProductV1 { Id = 1, Name = "Widget Pro",    Price = 19.99m },
        new ProductV1 { Id = 2, Name = "Gadget Ultra",  Price = 49.99m },
        new ProductV1 { Id = 3, Name = "Doohickey Max", Price = 9.99m  },
    ];

    /// <summary>
    /// Returns all products (v1 — Id, Name, Price only).
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductV1>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ProductV1>> GetAll() => Ok(_products);

    /// <summary>
    /// Returns a single product by ID (v1).
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductV1), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ProductV1> GetById(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }
}

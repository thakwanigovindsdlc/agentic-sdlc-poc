using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace agentic_sdlc_poc.Controllers;

/// <summary>
/// API Controller for managing mock products in memory.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<ProductDto> Products = new()
    {
        new ProductDto(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new ProductDto(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new ProductDto(3, "Ergonomic Stand", "Office", 45.00m, false)
    };

    private static readonly object LockObject = new();

    /// <summary>
    /// Retrieves all products from the in-memory mock store.
    /// </summary>
    /// <returns>A list of products.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        lock (LockObject)
        {
            return Ok(Products.ToList());
        }
    }

    /// <summary>
    /// Retrieves a specific product by its unique ID.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product object if found; otherwise, 404 Not Found.</returns>
    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        lock (LockObject)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Product Not Found",
                    Status = StatusCodes.Status404NotFound
                });
            }

            return Ok(product);
        }
    }

    /// <summary>
    /// Creates a new product in the in-memory mock store with auto-incremented ID.
    /// </summary>
    /// <param name="request">The creation payload.</param>
    /// <returns>The created product object with 201 Created and Location header.</returns>
    [HttpPost]
    public ActionResult<ProductDto> Create([FromBody] CreateProductDto request)
    {
        lock (LockObject)
        {
            var newId = Products.Count > 0 ? Products.Max(p => p.Id) + 1 : 1;
            var newProduct = new ProductDto(
                newId,
                request.Name,
                request.Category,
                request.Price,
                request.InStock
            );

            Products.Add(newProduct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newProduct.Id },
                newProduct
            );
        }
    }
}

/// <summary>
/// Data Transfer Object representing a product.
/// </summary>
public record ProductDto(int Id, string Name, string Category, decimal Price, bool InStock);

/// <summary>
/// Request payload DTO for creating a new product.
/// </summary>
public record CreateProductDto
{
    [Required(AllowEmptyStrings = false)]
    public string Name { get; init; } = string.Empty;

    public string Category { get; init; } = string.Empty;

    [Range(0.0, (double)decimal.MaxValue, ErrorMessage = "Price must be non-negative.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

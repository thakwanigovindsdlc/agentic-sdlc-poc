using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace agentic_sdlc_poc.Controllers;

/// <summary>
/// Controller for managing mock product items.
/// Self-contained prototype implementation with static in-memory state.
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
    /// Retrieves all products from the mock data store.
    /// </summary>
    /// <returns>A list of products.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetProducts()
    {
        lock (LockObject)
        {
            return Ok(Products.ToList());
        }
    }

    /// <summary>
    /// Retrieves a specific product by its unique identifier.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product payload or 404 Not Found if not found.</returns>
    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetProductById(int id)
    {
        lock (LockObject)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Product Not Found",
                    Status = 404,
                    Detail = $"Product with ID {id} does not exist."
                });
            }

            return Ok(product);
        }
    }

    /// <summary>
    /// Adds a new product to the in-memory mock collection.
    /// </summary>
    /// <param name="request">The creation payload.</param>
    /// <returns>The newly created product with assigned ID and Location header.</returns>
    [HttpPost]
    public ActionResult<ProductDto> CreateProduct([FromBody] CreateProductRequest request)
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
                nameof(GetProductById),
                new { id = newProduct.Id },
                newProduct
            );
        }
    }
}

/// <summary>
/// Data Transfer Object representing a product.
/// </summary>
public record ProductDto(
    int Id,
    string Name,
    string Category,
    decimal Price,
    bool InStock
);

/// <summary>
/// Request payload model for creating a product with validation annotations.
/// </summary>
public class CreateProductRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required and cannot be empty.")]
    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    [Range(0, (double)decimal.MaxValue, ErrorMessage = "Price must be a non-negative value.")]
    public decimal Price { get; set; }

    public bool InStock { get; set; }
}

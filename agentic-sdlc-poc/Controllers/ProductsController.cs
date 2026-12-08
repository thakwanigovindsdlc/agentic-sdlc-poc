using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace agentic_sdlc_poc.Controllers;

/// <summary>
/// Controller for managing mock products in-memory.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<ProductDto> MockProducts = new()
    {
        new ProductDto(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new ProductDto(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new ProductDto(3, "Ergonomic Stand", "Office", 45.00m, false)
    };

    private static readonly object LockObject = new();

    /// <summary>
    /// Retrieves all products from the mock list.
    /// </summary>
    /// <returns>A list of all products.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        lock (LockObject)
        {
            return Ok(MockProducts.ToList());
        }
    }

    /// <summary>
    /// Retrieves a product by its unique identifier.
    /// </summary>
    /// <param name="id">The product ID.</param>
    /// <returns>The product matching the ID, or 404 Not Found if not present.</returns>
    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        lock (LockObject)
        {
            var product = MockProducts.FirstOrDefault(p => p.Id == id);
            if (product is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Product Not Found",
                    Status = 404,
                    Detail = $"Product with ID {id} was not found."
                });
            }

            return Ok(product);
        }
    }

    /// <summary>
    /// Creates a new product and adds it to the mock list with an auto-incremented ID.
    /// </summary>
    /// <param name="request">The creation payload.</param>
    /// <returns>The newly created product with 201 Created status.</returns>
    [HttpPost]
    public ActionResult<ProductDto> Create([FromBody] CreateProductRequest request)
    {
        lock (LockObject)
        {
            var nextId = MockProducts.Count > 0 ? MockProducts.Max(p => p.Id) + 1 : 1;
            var newProduct = new ProductDto(nextId, request.Name, request.Category, request.Price, request.InStock);
            MockProducts.Add(newProduct);

            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
        }
    }
}

/// <summary>
/// Response DTO representing a product.
/// </summary>
public record ProductDto(int Id, string Name, string Category, decimal Price, bool InStock);

/// <summary>
/// Request payload for creating a product.
/// </summary>
public record CreateProductRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    public string Name { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Category is required.")]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

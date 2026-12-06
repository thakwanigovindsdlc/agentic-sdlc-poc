namespace agentic_sdlc_poc.Controllers;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly object _lock = new();

    private static readonly List<ProductDto> _products = new()
    {
        new(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new(3, "Ergonomic Stand", "Office", 45.00m, false)
    };

    [HttpGet]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        lock (_lock)
        {
            return Ok(_products.ToList());
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<ProductDto> GetById(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null)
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

    [HttpPost]
    public ActionResult<ProductDto> Create(CreateProductRequest request)
    {
        lock (_lock)
        {
            var nextId = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            var newProduct = new ProductDto(nextId, request.Name, request.Category, request.Price, request.InStock);
            _products.Add(newProduct);

            return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
        }
    }

    public static void ResetData()
    {
        lock (_lock)
        {
            _products.Clear();
            _products.AddRange(new List<ProductDto>
            {
                new(1, "Wireless Mouse", "Electronics", 29.99m, true),
                new(2, "Mechanical Keybd", "Electronics", 89.50m, true),
                new(3, "Ergonomic Stand", "Office", 45.00m, false)
            });
        }
    }
}

public record ProductDto(int Id, string Name, string Category, decimal Price, bool InStock);

public record CreateProductRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    public string Name { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false, ErrorMessage = "Category is required.")]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

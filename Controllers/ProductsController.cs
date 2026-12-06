using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly object _lock = new();

    private static readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Wireless Mouse", Category = "Electronics", Price = 29.99m, InStock = true },
        new Product { Id = 2, Name = "Mechanical Keybd", Category = "Electronics", Price = 89.50m, InStock = true },
        new Product { Id = 3, Name = "Ergonomic Stand", Category = "Office", Price = 45.00m, InStock = false }
    };

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ProductResponse>> GetAll()
    {
        lock (_lock)
        {
            var result = _products
                .Select(p => new ProductResponse(p.Id, p.Name, p.Category, p.Price, p.InStock))
                .ToList();

            return Ok(result);
        }
    }

    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<ProductResponse> GetById(int id)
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

            return Ok(new ProductResponse(product.Id, product.Name, product.Category, product.Price, product.InStock));
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ProductResponse> Create([FromBody] CreateProductRequest request)
    {
        lock (_lock)
        {
            var nextId = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            var product = new Product
            {
                Id = nextId,
                Name = request.Name,
                Category = request.Category,
                Price = request.Price,
                InStock = request.InStock
            };

            _products.Add(product);

            var response = new ProductResponse(product.Id, product.Name, product.Category, product.Price, product.InStock);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }
    }
}

public sealed class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool InStock { get; set; }
}

public sealed record ProductResponse(
    int Id,
    string Name,
    string Category,
    decimal Price,
    bool InStock
);

public sealed record CreateProductRequest
{
    [Required(ErrorMessage = "Name is required.", AllowEmptyStrings = false)]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

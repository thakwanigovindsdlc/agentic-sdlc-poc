using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace agentic_sdlc_poc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly object _lock = new();

    private static readonly List<Product> Products = new()
    {
        new Product(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new Product(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new Product(3, "Ergonomic Stand", "Office", 45.00m, false)
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        lock (_lock)
        {
            return Ok(Products.ToList());
        }
    }

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        lock (_lock)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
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
    public ActionResult<Product> Create([FromBody] CreateProductRequest request)
    {
        Product newProduct;
        lock (_lock)
        {
            var nextId = Products.Count > 0 ? Products.Max(p => p.Id) + 1 : 1;
            newProduct = new Product(
                nextId,
                request.Name,
                request.Category ?? string.Empty,
                request.Price,
                request.InStock
            );
            Products.Add(newProduct);
        }

        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }
}

public record Product(int Id, string Name, string Category, decimal Price, bool InStock);

public record CreateProductRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    public string Name { get; init; } = string.Empty;

    public string? Category { get; init; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

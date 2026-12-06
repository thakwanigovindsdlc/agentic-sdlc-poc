using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly object _lock = new();
    private static int _nextId = 4;

    private static readonly List<ProductDto> _products = new()
    {
        new ProductDto(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new ProductDto(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new ProductDto(3, "Ergonomic Stand", "Office", 45.00m, false)
    };

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ProductDto>> GetAll()
    {
        lock (_lock)
        {
            return Ok(_products.ToList());
        }
    }

    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<ProductDto> GetById(int id)
    {
        ProductDto? product;
        lock (_lock)
        {
            product = _products.FirstOrDefault(p => p.Id == id);
        }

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

    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ProductDto> Create([FromBody] CreateProductRequest request)
    {
        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, validationContext, validationResults, validateAllProperties: true))
        {
            foreach (var validationResult in validationResults)
            {
                var memberName = validationResult.MemberNames.FirstOrDefault() ?? string.Empty;
                ModelState.AddModelError(memberName, validationResult.ErrorMessage ?? "Validation error.");
            }
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        ProductDto newProduct;
        lock (_lock)
        {
            newProduct = new ProductDto(
                id: _nextId++,
                name: request.Name,
                category: request.Category,
                price: request.Price,
                inStock: request.InStock
            );
            _products.Add(newProduct);
        }

        if (HttpContext is not null)
        {
            HttpContext.Response.Headers.Location = $"/api/products/{newProduct.Id}";
        }

        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    public static void ResetState()
    {
        lock (_lock)
        {
            _products.Clear();
            _products.Add(new ProductDto(1, "Wireless Mouse", "Electronics", 29.99m, true));
            _products.Add(new ProductDto(2, "Mechanical Keybd", "Electronics", 89.50m, true));
            _products.Add(new ProductDto(3, "Ergonomic Stand", "Office", 45.00m, false));
            _nextId = 4;
        }
    }
}

public record ProductDto
{
    public ProductDto() { }

    public ProductDto(int id, string name, string category, decimal price, bool inStock)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        InStock = inStock;
    }

    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool InStock { get; init; }
}

public record CreateProductRequest
{
    public CreateProductRequest() { }

    public CreateProductRequest(string name, string category, decimal price, bool inStock)
    {
        Name = name;
        Category = category;
        Price = price;
        InStock = inStock;
    }

    [Required(ErrorMessage = "Name is required.", AllowEmptyStrings = false)]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }
}

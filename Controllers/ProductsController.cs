using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace YourProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly object _lock = new();

    private static readonly List<ProductDto> _products =
    [
        new(1, "Wireless Mouse", "Electronics", 29.99m, true),
        new(2, "Mechanical Keybd", "Electronics", 89.50m, true),
        new(3, "Ergonomic Stand", "Office", 45.00m, false)
    ];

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
    public ActionResult<ProductDto> Create([FromBody] CreateProductRequest request)
    {
        if (request is null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Request body cannot be null",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            ModelState.AddModelError(nameof(request.Name), "Name cannot be empty or whitespace.");
        }

        if (request.Price <= 0)
        {
            ModelState.AddModelError(nameof(request.Price), "Price must be greater than zero.");
        }

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, validationContext, validationResults, validateAllProperties: true))
        {
            foreach (var validationResult in validationResults)
            {
                foreach (var memberName in validationResult.MemberNames)
                {
                    if (!ModelState.ContainsKey(memberName))
                    {
                        ModelState.AddModelError(memberName, validationResult.ErrorMessage ?? "Validation error.");
                    }
                }
            }
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(new ValidationProblemDetails(ModelState)
            {
                Status = StatusCodes.Status400BadRequest
            });
        }

        lock (_lock)
        {
            int newId = _products.Count > 0 ? _products.Max(p => p.Id) + 1 : 1;
            var newProduct = new ProductDto(
                newId,
                request.Name,
                request.Category,
                request.Price,
                request.InStock
            );

            _products.Add(newProduct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = newProduct.Id },
                newProduct
            );
        }
    }

    public static void ResetMockData()
    {
        lock (_lock)
        {
            _products.Clear();
            _products.AddRange([
                new(1, "Wireless Mouse", "Electronics", 29.99m, true),
                new(2, "Mechanical Keybd", "Electronics", 89.50m, true),
                new(3, "Ergonomic Stand", "Office", 45.00m, false)
            ]);
        }
    }
}

public record ProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool InStock { get; init; }

    public ProductDto() { }

    public ProductDto(int id, string name, string category, decimal price, bool inStock)
    {
        Id = id;
        Name = name;
        Category = category;
        Price = price;
        InStock = inStock;
    }
}

public record CreateProductRequest
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Name is required.")]
    [RegularExpression(@"^(?!\s*$).+", ErrorMessage = "Name cannot be empty or whitespace.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    public string Category { get; init; } = string.Empty;

    [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; init; }

    public bool InStock { get; init; }

    public CreateProductRequest() { }

    public CreateProductRequest(string name, string category, decimal price, bool inStock)
    {
        Name = name;
        Category = category;
        Price = price;
        InStock = inStock;
    }
}

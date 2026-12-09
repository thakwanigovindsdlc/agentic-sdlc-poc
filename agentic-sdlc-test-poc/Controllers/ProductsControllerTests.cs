using System.ComponentModel.DataAnnotations;
using agentic_sdlc_poc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace agentic_sdlc_test_poc.Controllers;

/// <summary>
/// Unit tests for <see cref="ProductsController"/>.
/// </summary>
public class ProductsControllerTests
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController();
    }

    [Fact]
    public void GetAll_ReturnsOkResult_WithListOfProducts()
    {
        // Act
        var actionResult = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.NotNull(products);

        // Assert that seeded products exist in the response
        Assert.Contains(products, p => p.Id == 1 && p.Name == "Wireless Mouse" && p.Category == "Electronics" && p.Price == 29.99m && p.InStock);
        Assert.Contains(products, p => p.Id == 2 && p.Name == "Mechanical Keybd" && p.Category == "Electronics" && p.Price == 89.50m && p.InStock);
        Assert.Contains(products, p => p.Id == 3 && p.Name == "Ergonomic Stand" && p.Category == "Office" && p.Price == 45.00m && !p.InStock);
    }

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WithValidId_ReturnsOkResult_WithProduct(int id, string expectedName, string expectedCategory, double expectedPrice, bool expectedInStock)
    {
        // Act
        var actionResult = _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var product = Assert.IsType<ProductDto>(okResult.Value);

        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal((decimal)expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(-1)]
    [InlineData(0)]
    public void GetById_WithNonExistentId_ReturnsNotFoundResult_WithProblemDetails(int id)
    {
        // Act
        var actionResult = _controller.GetById(id);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);

        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
    }

    [Fact]
    public void Create_WithValidPayload_ReturnsCreatedAtActionResult_WithAutoIncrementedId()
    {
        // Arrange
        var request = new CreateProductDto
        {
            Name = "USB-C Dock",
            Category = "Electronics",
            Price = 79.99m,
            InStock = true
        };

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.True(createdProduct.Id > 0);
        Assert.Equal("USB-C Dock", createdProduct.Name);
        Assert.Equal("Electronics", createdProduct.Category);
        Assert.Equal(79.99m, createdProduct.Price);
        Assert.True(createdProduct.InStock);

        // Verify product can be fetched by the newly assigned ID
        var getResult = _controller.GetById(createdProduct.Id);
        var okResult = Assert.IsType<OkObjectResult>(getResult.Result);
        var fetchedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(createdProduct, fetchedProduct);
    }

    [Fact]
    public void CreateProductDto_Validation_RejectsEmptyNameAndNegativePrice()
    {
        // Arrange
        var invalidDto = new CreateProductDto
        {
            Name = "",
            Category = "Electronics",
            Price = -5.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(invalidDto);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(CreateProductDto.Name)));
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(CreateProductDto.Price)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateProductDto_Validation_FailsWhenNameIsInvalid(string? invalidName)
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = invalidName!,
            Category = "Electronics",
            Price = 10.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(dto);

        // Assert
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(CreateProductDto.Name)));
    }

    [Fact]
    public void CreateProductDto_Validation_FailsWhenPriceIsNegative()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "Valid Item",
            Category = "Electronics",
            Price = -0.01m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(dto);

        // Assert
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(CreateProductDto.Price)));
    }

    [Fact]
    public void CreateProductDto_Validation_PassesWhenPriceIsZero()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "Free Item",
            Category = "Electronics",
            Price = 0.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(dto);

        // Assert
        Assert.Empty(validationResults);
    }

    [Fact]
    public void CreateProductDto_Validation_PassesWhenPayloadIsValid()
    {
        // Arrange
        var dto = new CreateProductDto
        {
            Name = "USB-C Cable",
            Category = "Electronics",
            Price = 12.99m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(dto);

        // Assert
        Assert.Empty(validationResults);
    }

    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }
}

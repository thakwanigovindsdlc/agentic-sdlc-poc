namespace agentic_sdlc_test_poc.Controllers;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using agentic_sdlc_poc.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

public class ProductsControllerTests
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController();
    }

    [Fact]
    public void GetProducts_ReturnsOkResult_WithListOfProducts()
    {
        // Act
        var result = _controller.GetProducts();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.NotNull(products);
        Assert.True(products.Count() >= 3);

        var firstProduct = products.FirstOrDefault(p => p.Id == 1);
        Assert.NotNull(firstProduct);
        Assert.Equal("Wireless Mouse", firstProduct.Name);
        Assert.Equal("Electronics", firstProduct.Category);
        Assert.Equal(29.99m, firstProduct.Price);
        Assert.True(firstProduct.InStock);
    }

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetProductById_ExistingId_ReturnsOkResult_WithProduct(int id, string expectedName, string expectedCategory, double expectedPrice, bool expectedInStock)
    {
        // Act
        var result = _controller.GetProductById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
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
    public void GetProductById_NonExistingId_ReturnsNotFound_WithProblemDetails(int id)
    {
        // Act
        var result = _controller.GetProductById(id);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(404, notFoundResult.StatusCode);

        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(404, problemDetails.Status);
        Assert.Equal($"Product with ID {id} does not exist.", problemDetails.Detail);
    }

    [Fact]
    public void CreateProduct_ValidPayload_ReturnsCreatedAtActionResult_AndAddsProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "USB-C Dock",
            Category = "Electronics",
            Price = 79.99m,
            InStock = true
        };

        // Act
        var result = _controller.CreateProduct(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ProductsController.GetProductById), createdResult.ActionName);

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.True(createdProduct.Id > 0);
        Assert.Equal("USB-C Dock", createdProduct.Name);
        Assert.Equal("Electronics", createdProduct.Category);
        Assert.Equal(79.99m, createdProduct.Price);
        Assert.True(createdProduct.InStock);

        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));
        Assert.Equal(createdProduct.Id, createdResult.RouteValues["id"]);

        // Verify it can be retrieved by ID
        var getResult = _controller.GetProductById(createdProduct.Id);
        var okGetResult = Assert.IsType<OkObjectResult>(getResult.Result);
        var fetchedProduct = Assert.IsType<ProductDto>(okGetResult.Value);
        Assert.Equal(createdProduct.Id, fetchedProduct.Id);
        Assert.Equal("USB-C Dock", fetchedProduct.Name);
    }

    [Theory]
    [InlineData("", "Electronics", 29.99, false, "Name")]
    [InlineData("   ", "Electronics", 29.99, false, "Name")]
    [InlineData(null, "Electronics", 29.99, false, "Name")]
    [InlineData("Valid Product", "Electronics", -5.00, false, "Price")]
    [InlineData("Valid Product", "Electronics", -0.01, false, "Price")]
    public void CreateProductRequest_Validation_FailsForInvalidInputs(string? name, string category, double price, bool inStock, string expectedMemberName)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = name!,
            Category = category,
            Price = (decimal)price,
            InStock = inStock
        };

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        // Act
        bool isValid = Validator.TryValidateObject(request, validationContext, validationResults, validateAllProperties: true);

        // Assert
        Assert.False(isValid);
        Assert.Contains(validationResults, vr => vr.MemberNames.Contains(expectedMemberName));
    }

    [Fact]
    public void CreateProductRequest_Validation_FailsForBothNameAndPrice_WhenBothAreInvalid()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "",
            Category = "Electronics",
            Price = -5.00m,
            InStock = true
        };

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        // Act
        bool isValid = Validator.TryValidateObject(request, validationContext, validationResults, validateAllProperties: true);

        // Assert
        Assert.False(isValid);
        var memberNames = validationResults.SelectMany(vr => vr.MemberNames).ToList();
        Assert.Contains("Name", memberNames);
        Assert.Contains("Price", memberNames);
    }

    [Theory]
    [InlineData("Valid Product", "Category", 0.0, true)]
    [InlineData("Valid Product", "Category", 100.50, false)]
    public void CreateProductRequest_Validation_PassesForValidInputs(string name, string category, double price, bool inStock)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = name,
            Category = category,
            Price = (decimal)price,
            InStock = inStock
        };

        var validationContext = new ValidationContext(request);
        var validationResults = new List<ValidationResult>();

        // Act
        bool isValid = Validator.TryValidateObject(request, validationContext, validationResults, validateAllProperties: true);

        // Assert
        Assert.True(isValid);
        Assert.Empty(validationResults);
    }
}

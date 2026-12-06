using System.ComponentModel.DataAnnotations;
using Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace SampleWebApi.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController();
    }

    [Fact]
    public void GetAll_ReturnsOkResult_WithInitialSeedProducts()
    {
        // Act
        var result = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var products = Assert.IsAssignableFrom<IEnumerable<ProductResponse>>(okResult.Value).ToList();
        Assert.True(products.Count >= 3, "Expected at least the 3 seed products in the in-memory list.");

        var firstProduct = products.FirstOrDefault(p => p.Id == 1);
        Assert.NotNull(firstProduct);
        Assert.Equal("Wireless Mouse", firstProduct.Name);
        Assert.Equal("Electronics", firstProduct.Category);
        Assert.Equal(29.99m, firstProduct.Price);
        Assert.True(firstProduct.InStock);

        var secondProduct = products.FirstOrDefault(p => p.Id == 2);
        Assert.NotNull(secondProduct);
        Assert.Equal("Mechanical Keybd", secondProduct.Name);
        Assert.Equal("Electronics", secondProduct.Category);
        Assert.Equal(89.50m, secondProduct.Price);
        Assert.True(secondProduct.InStock);

        var thirdProduct = products.FirstOrDefault(p => p.Id == 3);
        Assert.NotNull(thirdProduct);
        Assert.Equal("Ergonomic Stand", thirdProduct.Name);
        Assert.Equal("Office", thirdProduct.Category);
        Assert.Equal(45.00m, thirdProduct.Price);
        Assert.False(thirdProduct.InStock);
    }

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_ExistingSeedId_ReturnsOkResult_WithMatchingProduct(
        int id,
        string expectedName,
        string expectedCategory,
        double expectedPrice,
        bool expectedInStock)
    {
        // Act
        var result = _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var product = Assert.IsType<ProductResponse>(okResult.Value);
        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal((decimal)expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(99999)]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetById_NonExistentId_ReturnsNotFound_WithProblemDetails(int nonExistentId)
    {
        // Act
        var result = _controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);

        var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problem.Title);
        Assert.Equal(StatusCodes.Status404NotFound, problem.Status);
    }

    [Fact]
    public void Create_ValidProductPayload_ReturnsCreatedAtActionResult_AndPersistsItem()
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
        var result = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);

        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));

        var response = Assert.IsType<ProductResponse>(createdResult.Value);
        Assert.Equal(createdResult.RouteValues["id"], response.Id);
        Assert.True(response.Id >= 4, "Created product ID should be auto-incremented to at least 4.");
        Assert.Equal(request.Name, response.Name);
        Assert.Equal(request.Category, response.Category);
        Assert.Equal(request.Price, response.Price);
        Assert.Equal(request.InStock, response.InStock);

        // Verify retrieval of newly created product via GetById
        var fetchResult = _controller.GetById(response.Id);
        var okFetchResult = Assert.IsType<OkObjectResult>(fetchResult.Result);
        var fetchedProduct = Assert.IsType<ProductResponse>(okFetchResult.Value);
        Assert.Equal(response.Id, fetchedProduct.Id);
        Assert.Equal("USB-C Dock", fetchedProduct.Name);
    }

    [Fact]
    public void CreateProductRequest_EmptyNameAndNegativePrice_FailsValidation()
    {
        // Arrange - Gherkin scenario payload
        var request = new CreateProductRequest
        {
            Name = "",
            Category = "Electronics",
            Price = -5.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateDto(request);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Name)));
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Theory]
    [InlineData(0.00)]
    [InlineData(-0.01)]
    [InlineData(-100.50)]
    public void CreateProductRequest_PriceLessThanOrEqualToZero_FailsValidation(double invalidPrice)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Monitor Stand",
            Category = "Office",
            Price = (decimal)invalidPrice,
            InStock = true
        };

        // Act
        var validationResults = ValidateDto(request);

        // Assert
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(1.00)]
    [InlineData(9999.99)]
    public void CreateProductRequest_PriceGreaterThanZero_PassesValidation(double validPrice)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Desk Mat",
            Category = "Office",
            Price = (decimal)validPrice,
            InStock = true
        };

        // Act
        var validationResults = ValidateDto(request);

        // Assert
        Assert.DoesNotContain(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Fact]
    public void CreateProductRequest_MissingCategory_FailsValidation()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Webcam",
            Category = string.Empty,
            Price = 49.99m,
            InStock = true
        };

        // Act
        var validationResults = ValidateDto(request);

        // Assert
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Category)));
    }

    [Fact]
    public void CreateProductRequest_ValidPayload_PassesValidation()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Noise Cancelling Headphones",
            Category = "Electronics",
            Price = 199.99m,
            InStock = true
        };

        // Act
        var validationResults = ValidateDto(request);

        // Assert
        Assert.Empty(validationResults);
    }

    private static IList<ValidationResult> ValidateDto(object model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }
}

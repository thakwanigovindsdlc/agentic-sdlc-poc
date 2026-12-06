namespace agentic_sdlc_test_poc.Controllers;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using agentic_sdlc_poc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

public class ProductsControllerTests : IDisposable
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        ProductsController.ResetData();
        _controller = new ProductsController();
    }

    public void Dispose()
    {
        ProductsController.ResetData();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public void GetAll_ReturnsOkWithAllProducts()
    {
        // Act
        var result = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(3, products.Count);

        var firstProduct = products[0];
        Assert.Equal(1, firstProduct.Id);
        Assert.Equal("Wireless Mouse", firstProduct.Name);
        Assert.Equal("Electronics", firstProduct.Category);
        Assert.Equal(29.99m, firstProduct.Price);
        Assert.True(firstProduct.InStock);

        var secondProduct = products[1];
        Assert.Equal(2, secondProduct.Id);
        Assert.Equal("Mechanical Keybd", secondProduct.Name);
        Assert.Equal("Electronics", secondProduct.Category);
        Assert.Equal(89.50m, secondProduct.Price);
        Assert.True(secondProduct.InStock);

        var thirdProduct = products[2];
        Assert.Equal(3, thirdProduct.Id);
        Assert.Equal("Ergonomic Stand", thirdProduct.Name);
        Assert.Equal("Office", thirdProduct.Category);
        Assert.Equal(45.00m, thirdProduct.Price);
        Assert.False(thirdProduct.InStock);
    }

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WhenProductExists_ReturnsOkWithProduct(
        int id,
        string expectedName,
        string expectedCategory,
        decimal expectedPrice,
        bool expectedInStock)
    {
        // Act
        var result = _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var product = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal(expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(0)]
    [InlineData(-1)]
    public void GetById_WhenProductDoesNotExist_ReturnsNotFoundWithProblemDetails(int nonExistentId)
    {
        // Act
        var result = _controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);

        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
    }

    [Fact]
    public void Create_WithValidRequest_ReturnsCreatedAtActionWithIncrementedId()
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
        Assert.Equal(4, createdResult.RouteValues["id"]);

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(4, createdProduct.Id);
        Assert.Equal("USB-C Dock", createdProduct.Name);
        Assert.Equal("Electronics", createdProduct.Category);
        Assert.Equal(79.99m, createdProduct.Price);
        Assert.True(createdProduct.InStock);

        // Verify persistence in in-memory list via GetById
        var getResult = _controller.GetById(4);
        var okResult = Assert.IsType<OkObjectResult>(getResult.Result);
        var retrievedProduct = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(4, retrievedProduct.Id);
        Assert.Equal("USB-C Dock", retrievedProduct.Name);
    }

    [Fact]
    public void Create_ValidRequest_PassesModelValidation()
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
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Empty(validationResults);
    }

    [Fact]
    public void CreateProductRequest_WhenNameEmptyAndPriceNegative_HasValidationErrors()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "",
            Category = "Electronics",
            Price = -5.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Equal(2, validationResults.Count);
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Name)));
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateProductRequest_WhenNameIsEmptyOrWhitespace_FailsValidation(string invalidName)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = invalidName,
            Category = "Electronics",
            Price = 19.99m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Name)));
    }

    [Theory]
    [InlineData(0.00)]
    [InlineData(-0.01)]
    [InlineData(-5.00)]
    [InlineData(-100.00)]
    public void CreateProductRequest_WhenPriceIsZeroOrNegative_FailsValidation(decimal invalidPrice)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Valid Name",
            Category = "Electronics",
            Price = invalidPrice,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Fact]
    public void CreateProductRequest_WhenPriceIsMinimumAllowed_PassesValidation()
    {
        // Arrange (0.01 is minimum boundary for Range(0.01, double.MaxValue))
        var request = new CreateProductRequest
        {
            Name = "Budget Item",
            Category = "Office",
            Price = 0.01m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Empty(validationResults);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateProductRequest_WhenCategoryIsEmptyOrWhitespace_FailsValidation(string invalidCategory)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Valid Name",
            Category = invalidCategory,
            Price = 15.00m,
            InStock = false
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Category)));
    }

    [Fact]
    public void ResetData_RestoresInitialSeedData()
    {
        // Arrange: modify state by creating an extra product
        _controller.Create(new CreateProductRequest
        {
            Name = "Temporary Monitor",
            Category = "Electronics",
            Price = 199.99m,
            InStock = true
        });

        var getAllResultBeforeReset = _controller.GetAll();
        var okBefore = Assert.IsType<OkObjectResult>(getAllResultBeforeReset.Result);
        var productsBefore = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okBefore.Value);
        Assert.Equal(4, productsBefore.Count());

        // Act
        ProductsController.ResetData();

        // Assert
        var getAllResultAfterReset = _controller.GetAll();
        var okAfter = Assert.IsType<OkObjectResult>(getAllResultAfterReset.Result);
        var productsAfter = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okAfter.Value);
        Assert.Equal(3, productsAfter.Count());
    }

    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }
}

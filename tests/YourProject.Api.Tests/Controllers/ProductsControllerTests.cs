using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using YourProject.Api.Controllers;

namespace YourProject.Api.Tests.Controllers;

[CollectionDefinition("ProductsControllerTests", DisableParallelization = true)]
public class ProductsControllerTestCollection
{
}

[Collection("ProductsControllerTests")]
public class ProductsControllerTests : IDisposable
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        ProductsController.ResetMockData();
        _controller = new ProductsController();
    }

    public void Dispose()
    {
        ProductsController.ResetMockData();
    }

    #region GET /api/products Tests

    [Fact]
    public void GetAll_ReturnsOkResult_WithInitialSeedProducts()
    {
        // Act
        ActionResult<IEnumerable<ProductDto>> result = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();
        Assert.Equal(3, products.Count);

        var first = products[0];
        Assert.Equal(1, first.Id);
        Assert.Equal("Wireless Mouse", first.Name);
        Assert.Equal("Electronics", first.Category);
        Assert.Equal(29.99m, first.Price);
        Assert.True(first.InStock);

        var second = products[1];
        Assert.Equal(2, second.Id);
        Assert.Equal("Mechanical Keybd", second.Name);
        Assert.Equal("Electronics", second.Category);
        Assert.Equal(89.50m, second.Price);
        Assert.True(second.InStock);

        var third = products[2];
        Assert.Equal(3, third.Id);
        Assert.Equal("Ergonomic Stand", third.Name);
        Assert.Equal("Office", third.Category);
        Assert.Equal(45.00m, third.Price);
        Assert.False(third.InStock);
    }

    #endregion

    #region GET /api/products/{id} Tests

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WithExistingId_ReturnsOkResult_WithMatchingProduct(
        int id,
        string expectedName,
        string expectedCategory,
        decimal expectedPrice,
        bool expectedInStock)
    {
        // Act
        ActionResult<ProductDto> result = _controller.GetById(id);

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
    public void GetById_WithNonExistentId_ReturnsNotFoundResult_WithProblemDetails(int nonExistentId)
    {
        // Act
        ActionResult<ProductDto> result = _controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);

        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
    }

    #endregion

    #region POST /api/products Tests

    [Fact]
    public void Create_WithValidRequest_ReturnsCreatedAtActionResult_WithAutoIncrementedId()
    {
        // Arrange
        var request = new CreateProductRequest("USB-C Dock", "Electronics", 79.99m, true);

        // Act
        ActionResult<ProductDto> result = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));
        Assert.Equal(4, createdResult.RouteValues["id"]);

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(4, createdProduct.Id);
        Assert.Equal("USB-C Dock", createdProduct.Name);
        Assert.Equal("Electronics", createdProduct.Category);
        Assert.Equal(79.99m, createdProduct.Price);
        Assert.True(createdProduct.InStock);

        // Verify product was appended to collection
        ActionResult<ProductDto> fetchedResult = _controller.GetById(4);
        var fetchOk = Assert.IsType<OkObjectResult>(fetchedResult.Result);
        var fetchedProduct = Assert.IsType<ProductDto>(fetchOk.Value);
        Assert.Equal(4, fetchedProduct.Id);
        Assert.Equal("USB-C Dock", fetchedProduct.Name);
    }

    [Fact]
    public void Create_WithBoundaryMinPositivePrice_ReturnsCreatedAtActionResult()
    {
        // Arrange - Minimum valid boundary price (0.01)
        var request = new CreateProductRequest("Affordable Cable", "Accessories", 0.01m, true);

        // Act
        ActionResult<ProductDto> result = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(0.01m, createdProduct.Price);
    }

    [Fact]
    public void Create_WithNullRequest_ReturnsBadRequest_WithProblemDetails()
    {
        // Act
        ActionResult<ProductDto> result = _controller.Create(null!);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var problemDetails = Assert.IsType<ProblemDetails>(badRequestResult.Value);
        Assert.Equal("Request body cannot be null", problemDetails.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
    }

    [Fact]
    public void Create_WithInvalidNameAndNegativePrice_ReturnsBadRequest_WithValidationErrors()
    {
        // Arrange - Matches Gherkin @post-validation scenario
        var request = new CreateProductRequest("", "Electronics", -5.00m, true);

        // Act
        ActionResult<ProductDto> result = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var validationProblem = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, validationProblem.Status);
        Assert.True(validationProblem.Errors.ContainsKey(nameof(CreateProductRequest.Name)));
        Assert.True(validationProblem.Errors.ContainsKey(nameof(CreateProductRequest.Price)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Create_WithEmptyOrWhitespaceName_ReturnsBadRequest_WithValidationErrorForName(string invalidName)
    {
        // Arrange
        var request = new CreateProductRequest(invalidName, "Electronics", 15.00m, true);

        // Act
        ActionResult<ProductDto> result = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var validationProblem = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
        Assert.True(validationProblem.Errors.ContainsKey(nameof(CreateProductRequest.Name)));
    }

    [Theory]
    [InlineData(0.00)]
    [InlineData(-0.01)]
    [InlineData(-100.00)]
    public void Create_WithZeroOrNegativePrice_ReturnsBadRequest_WithValidationErrorForPrice(decimal invalidPrice)
    {
        // Arrange
        var request = new CreateProductRequest("Valid Name", "Electronics", invalidPrice, true);

        // Act
        ActionResult<ProductDto> result = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var validationProblem = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);
        Assert.True(validationProblem.Errors.ContainsKey(nameof(CreateProductRequest.Price)));
    }

    #endregion
}

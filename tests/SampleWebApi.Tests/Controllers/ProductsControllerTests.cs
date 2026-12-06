using System.ComponentModel.DataAnnotations;
using Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Xunit;

namespace SampleWebApi.Tests.Controllers;

[Collection("ProductsControllerTests")]
public class ProductsControllerTests : IDisposable
{
    private static readonly object _testSyncLock = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        Monitor.Enter(_testSyncLock);
        ProductsController.ResetState();
        _controller = new ProductsController();
    }

    public void Dispose()
    {
        ProductsController.ResetState();
        Monitor.Exit(_testSyncLock);
    }

    #region GET /api/products

    [Fact]
    public void GetAll_ReturnsOkResult_WithInitialSeedProducts()
    {
        // Act
        var actionResult = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        var productList = products.ToList();

        Assert.Equal(3, productList.Count);

        var firstProduct = productList[0];
        Assert.Equal(1, firstProduct.Id);
        Assert.Equal("Wireless Mouse", firstProduct.Name);
        Assert.Equal("Electronics", firstProduct.Category);
        Assert.Equal(29.99m, firstProduct.Price);
        Assert.True(firstProduct.InStock);

        var secondProduct = productList[1];
        Assert.Equal(2, secondProduct.Id);
        Assert.Equal("Mechanical Keybd", secondProduct.Name);
        Assert.Equal("Electronics", secondProduct.Category);
        Assert.Equal(89.50m, secondProduct.Price);
        Assert.True(secondProduct.InStock);

        var thirdProduct = productList[2];
        Assert.Equal(3, thirdProduct.Id);
        Assert.Equal("Ergonomic Stand", thirdProduct.Name);
        Assert.Equal("Office", thirdProduct.Category);
        Assert.Equal(45.00m, thirdProduct.Price);
        Assert.False(thirdProduct.InStock);
    }

    [Fact]
    public void GetAll_ReturnsNewlyCreatedProduct_AfterProductIsAdded()
    {
        // Arrange
        var newProductRequest = new CreateProductRequest("Desk Lamp", "Office", 19.99m, true);
        _controller.Create(newProductRequest);

        // Act
        var actionResult = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var productList = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();

        Assert.Equal(4, productList.Count);
        Assert.Contains(productList, p => p.Name == "Desk Lamp" && p.Price == 19.99m);
    }

    #endregion

    #region GET /api/products/{id}

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WhenProductExists_ReturnsOkResultWithExpectedProduct(
        int id,
        string expectedName,
        string expectedCategory,
        decimal expectedPrice,
        bool expectedInStock)
    {
        // Act
        var actionResult = _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var product = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal(expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    [InlineData(-1)]
    public void GetById_WhenProductDoesNotExist_ReturnsNotFoundWithProblemDetails(int nonExistentId)
    {
        // Act
        var actionResult = _controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);

        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
    }

    #endregion

    #region POST /api/products

    [Fact]
    public void Create_WithValidPayload_ReturnsCreatedAtActionResult_AndSetsLocationHeader()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        var request = new CreateProductRequest("USB-C Dock", "Electronics", 79.99m, true);

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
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

        // Verify Location header
        Assert.Equal("/api/products/4", httpContext.Response.Headers.Location);
    }

    [Fact]
    public void Create_WithoutHttpContext_StillReturnsCreatedAtActionResult()
    {
        // Arrange (ControllerContext.HttpContext is null by default)
        var request = new CreateProductRequest("Monitor Arm", "Office", 59.90m, false);

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(4, createdProduct.Id);
        Assert.Equal("Monitor Arm", createdProduct.Name);
        Assert.Equal("Office", createdProduct.Category);
        Assert.Equal(59.90m, createdProduct.Price);
        Assert.False(createdProduct.InStock);
    }

    [Fact]
    public void Create_SequentialCreations_AutoIncrementsIdsCorrectly()
    {
        // Arrange & Act
        var result1 = _controller.Create(new CreateProductRequest("Item 1", "Office", 10.00m, true));
        var result2 = _controller.Create(new CreateProductRequest("Item 2", "Office", 20.00m, true));

        // Assert
        var created1 = Assert.IsType<CreatedAtActionResult>(result1.Result);
        var product1 = Assert.IsType<ProductDto>(created1.Value);
        Assert.Equal(4, product1.Id);

        var created2 = Assert.IsType<CreatedAtActionResult>(result2.Result);
        var product2 = Assert.IsType<ProductDto>(created2.Value);
        Assert.Equal(5, product2.Id);
    }

    [Fact]
    public void Create_WithValidBoundaryPrice_ReturnsCreated()
    {
        // Arrange: Price of 0.01 is the minimum allowed boundary
        var request = new CreateProductRequest("Budget Cable", "Electronics", 0.01m, true);

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(0.01m, createdProduct.Price);
    }

    [Fact]
    public void Create_WithEmptyNameAndNegativePrice_ReturnsBadRequest_WithModelErrorsForBoth()
    {
        // Arrange: Gherkin scenario @post-validation
        var invalidRequest = new CreateProductRequest("", "Electronics", -5.00m, true);

        // Act
        var actionResult = _controller.Create(invalidRequest);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var modelState = Assert.IsAssignableFrom<ModelStateDictionary>(badRequestResult.Value);
        Assert.False(modelState.IsValid);
        Assert.True(modelState.ContainsKey(nameof(CreateProductRequest.Name)));
        Assert.True(modelState.ContainsKey(nameof(CreateProductRequest.Price)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ReturnsBadRequest(string invalidName)
    {
        // Arrange
        var request = new CreateProductRequest(invalidName, "Electronics", 15.00m, true);

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var modelState = Assert.IsAssignableFrom<ModelStateDictionary>(badRequestResult.Value);
        Assert.True(modelState.ContainsKey(nameof(CreateProductRequest.Name)));
    }

    [Theory]
    [InlineData(0.00)]
    [InlineData(-0.01)]
    [InlineData(-100.00)]
    public void Create_WithZeroOrNegativePrice_ReturnsBadRequest(decimal invalidPrice)
    {
        // Arrange
        var request = new CreateProductRequest("Valid Name", "Electronics", invalidPrice, true);

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var modelState = Assert.IsAssignableFrom<ModelStateDictionary>(badRequestResult.Value);
        Assert.True(modelState.ContainsKey(nameof(CreateProductRequest.Price)));
    }

    [Fact]
    public void Create_WithMissingCategory_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Valid Name",
            Category = "", // empty category violates [Required]
            Price = 10.00m,
            InStock = true
        };

        // Act
        var actionResult = _controller.Create(request);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var modelState = Assert.IsAssignableFrom<ModelStateDictionary>(badRequestResult.Value);
        Assert.True(modelState.ContainsKey(nameof(CreateProductRequest.Category)));
    }

    [Fact]
    public void Create_WhenPreExistingModelStateErrorExists_ReturnsBadRequest()
    {
        // Arrange
        _controller.ModelState.AddModelError("CustomError", "Manual test error");
        var validRequest = new CreateProductRequest("Valid Item", "Office", 12.50m, true);

        // Act
        var actionResult = _controller.Create(validRequest);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var modelState = Assert.IsAssignableFrom<ModelStateDictionary>(badRequestResult.Value);
        Assert.True(modelState.ContainsKey("CustomError"));
    }

    #endregion

    #region State Reset Verification

    [Fact]
    public void ResetState_RestoresOriginalSeedItemsAndNextId()
    {
        // Arrange
        _controller.Create(new CreateProductRequest("Item 4", "Electronics", 10.00m, true));
        _controller.Create(new CreateProductRequest("Item 5", "Electronics", 20.00m, true));

        // Act
        ProductsController.ResetState();

        // Assert
        var actionResult = _controller.GetAll();
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value).ToList();

        Assert.Equal(3, products.Count);

        var nextCreated = _controller.Create(new CreateProductRequest("New Item", "Electronics", 30.00m, true));
        var createdResult = Assert.IsType<CreatedAtActionResult>(nextCreated.Result);
        var product = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(4, product.Id);
    }

    #endregion
}
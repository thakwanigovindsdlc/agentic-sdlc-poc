using System.ComponentModel.DataAnnotations;
using agentic_sdlc_poc.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace agentic_sdlc_test_poc.Controllers;

public class ProductsControllerTests
{
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController();
    }

    #region Helper Methods

    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }

    #endregion

    #region GET /api/products (GetAll) Tests

    [Fact]
    public void GetAll_ReturnsOkResult_WithListOfProducts()
    {
        // Act
        var result = _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
        Assert.NotNull(products);

        var productList = products.ToList();
        Assert.True(productList.Count >= 3, "Expected at least the 3 initial mock products.");

        // Verify initial seed products exist with exact properties
        var mouse = Assert.Single(productList, p => p.Id == 1);
        Assert.Equal("Wireless Mouse", mouse.Name);
        Assert.Equal("Electronics", mouse.Category);
        Assert.Equal(29.99m, mouse.Price);
        Assert.True(mouse.InStock);

        var keyboard = Assert.Single(productList, p => p.Id == 2);
        Assert.Equal("Mechanical Keybd", keyboard.Name);
        Assert.Equal("Electronics", keyboard.Category);
        Assert.Equal(89.50m, keyboard.Price);
        Assert.True(keyboard.InStock);

        var stand = Assert.Single(productList, p => p.Id == 3);
        Assert.Equal("Ergonomic Stand", stand.Name);
        Assert.Equal("Office", stand.Category);
        Assert.Equal(45.00m, stand.Price);
        Assert.False(stand.InStock);
    }

    #endregion

    #region GET /api/products/{id} (GetById) Tests

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WhenProductExists_ReturnsOkResult_WithMatchingProduct(
        int id, string expectedName, string expectedCategory, decimal expectedPrice, bool expectedInStock)
    {
        // Act
        var result = _controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var product = Assert.IsType<Product>(okResult.Value);
        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal(expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Theory]
    [InlineData(999)]
    [InlineData(-1)]
    [InlineData(0)]
    public void GetById_WhenProductDoesNotExist_ReturnsNotFoundResult_WithProblemDetails(int nonExistentId)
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

    #endregion

    #region POST /api/products (Create) Tests

    [Fact]
    public void Create_WithValidPayload_ReturnsCreatedAtActionResult_AndPersistsProduct()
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
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode ?? StatusCodes.Status201Created);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);

        var createdProduct = Assert.IsType<Product>(createdResult.Value);
        Assert.True(createdProduct.Id > 0);
        Assert.Equal(request.Name, createdProduct.Name);
        Assert.Equal(request.Category, createdProduct.Category);
        Assert.Equal(request.Price, createdProduct.Price);
        Assert.Equal(request.InStock, createdProduct.InStock);

        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));
        Assert.Equal(createdProduct.Id, createdResult.RouteValues["id"]);

        // Verify the newly created product is retrievable via GetById
        var fetchResult = _controller.GetById(createdProduct.Id);
        var fetchOk = Assert.IsType<OkObjectResult>(fetchResult.Result);
        var fetchedProduct = Assert.IsType<Product>(fetchOk.Value);
        Assert.Equal(createdProduct, fetchedProduct);
    }

    [Fact]
    public void Create_WithNullCategory_DefaultsCategoryToEmptyString()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Categoryless Gadget",
            Category = null,
            Price = 19.99m,
            InStock = false
        };

        // Act
        var result = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var createdProduct = Assert.IsType<Product>(createdResult.Value);
        Assert.Equal(string.Empty, createdProduct.Category);
    }

    #endregion

    #region DTO Validation Tests (CreateProductRequest)

    [Fact]
    public void CreateProductRequest_WithValidData_PassesValidation()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Valid Product",
            Category = "Gadgets",
            Price = 10.50m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Empty(validationResults);
    }

    [Fact]
    public void CreateProductRequest_WithBoundaryMinimumPrice_PassesValidation()
    {
        // Arrange (Range minimum is 0.01)
        var request = new CreateProductRequest
        {
            Name = "Penny Candy",
            Category = "Snacks",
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
    public void CreateProductRequest_WithEmptyOrWhitespaceName_FailsValidation(string invalidName)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = invalidName,
            Category = "Electronics",
            Price = 50.00m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Name)));
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-0.01)]
    [InlineData(-5.0)]
    public void CreateProductRequest_WithZeroOrNegativePrice_FailsValidation(double invalidPrice)
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Valid Name",
            Category = "Electronics",
            Price = (decimal)invalidPrice,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.NotEmpty(validationResults);
        var priceError = Assert.Single(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
        Assert.Equal("Price must be greater than zero.", priceError.ErrorMessage);
    }

    [Fact]
    public void CreateProductRequest_WithInvalidNameAndNegativePrice_FailsValidationForBothFields()
    {
        // Arrange matching Gherkin @post-validation scenario:
        // Name is empty ("") and Price is negative (-5.00)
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
        Assert.True(validationResults.Count >= 2);
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Name)));
        Assert.Contains(validationResults, v => v.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    #endregion
}

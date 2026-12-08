using System.ComponentModel.DataAnnotations;
using agentic_sdlc_poc.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace agentic_sdlc_test_poc.Controllers;

public class ProductsControllerTests
{
    private static IList<ValidationResult> ValidateModel(object model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model, null, null);
        Validator.TryValidateObject(model, validationContext, validationResults, true);
        return validationResults;
    }

    [Fact]
    public void GetAll_ReturnsOkObjectResult_WithMockProductsList()
    {
        // Arrange
        var controller = new ProductsController();

        // Act
        var result = controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var products = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
        Assert.NotNull(products);

        // Ensure seed products are included in the response
        var productList = products.ToList();
        Assert.True(productList.Count >= 3);

        var firstProduct = Assert.Single(productList, p => p.Id == 1);
        Assert.Equal("Wireless Mouse", firstProduct.Name);
        Assert.Equal("Electronics", firstProduct.Category);
        Assert.Equal(29.99m, firstProduct.Price);
        Assert.True(firstProduct.InStock);
    }

    [Theory]
    [InlineData(1, "Wireless Mouse", "Electronics", 29.99, true)]
    [InlineData(2, "Mechanical Keybd", "Electronics", 89.50, true)]
    [InlineData(3, "Ergonomic Stand", "Office", 45.00, false)]
    public void GetById_WithValidId_ReturnsOkObjectResultWithProduct(
        int id,
        string expectedName,
        string expectedCategory,
        double expectedPrice,
        bool expectedInStock)
    {
        // Arrange
        var controller = new ProductsController();

        // Act
        var result = controller.GetById(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var product = Assert.IsType<ProductDto>(okResult.Value);
        Assert.Equal(id, product.Id);
        Assert.Equal(expectedName, product.Name);
        Assert.Equal(expectedCategory, product.Category);
        Assert.Equal((decimal)expectedPrice, product.Price);
        Assert.Equal(expectedInStock, product.InStock);
    }

    [Fact]
    public void GetById_WithNonExistentId_ReturnsNotFoundObjectResultWithProblemDetails()
    {
        // Arrange
        var controller = new ProductsController();
        int nonExistentId = 999;

        // Act
        var result = controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal("Product Not Found", problemDetails.Title);
        Assert.Equal(404, problemDetails.Status);
        Assert.Equal($"Product with ID {nonExistentId} was not found.", problemDetails.Detail);
    }

    [Fact]
    public void Create_WithValidRequest_ReturnsCreatedAtActionResultWithNewProduct()
    {
        // Arrange
        var controller = new ProductsController();
        var request = new CreateProductRequest
        {
            Name = "USB-C Dock",
            Category = "Electronics",
            Price = 79.99m,
            InStock = true
        };

        // Act
        var result = controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ProductsController.GetById), createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.True(createdResult.RouteValues.ContainsKey("id"));

        var createdProduct = Assert.IsType<ProductDto>(createdResult.Value);
        Assert.Equal(createdResult.RouteValues["id"], createdProduct.Id);
        Assert.Equal(request.Name, createdProduct.Name);
        Assert.Equal(request.Category, createdProduct.Category);
        Assert.Equal(request.Price, createdProduct.Price);
        Assert.Equal(request.InStock, createdProduct.InStock);
        Assert.True(createdProduct.Id > 0);
    }

    [Fact]
    public void CreateProductRequest_Validation_InvalidNameAndPrice_FailsValidation()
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
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, vr => vr.MemberNames.Contains(nameof(CreateProductRequest.Name)));
        Assert.Contains(validationResults, vr => vr.MemberNames.Contains(nameof(CreateProductRequest.Price)));
    }

    [Fact]
    public void CreateProductRequest_Validation_EmptyCategory_FailsValidation()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "Gaming Headset",
            Category = "",
            Price = 49.99m,
            InStock = true
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.NotEmpty(validationResults);
        Assert.Contains(validationResults, vr => vr.MemberNames.Contains(nameof(CreateProductRequest.Category)));
    }

    [Fact]
    public void CreateProductRequest_Validation_ValidPayload_PassesValidation()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            Name = "4K Monitor",
            Category = "Electronics",
            Price = 299.99m,
            InStock = false
        };

        // Act
        var validationResults = ValidateModel(request);

        // Assert
        Assert.Empty(validationResults);
    }
}

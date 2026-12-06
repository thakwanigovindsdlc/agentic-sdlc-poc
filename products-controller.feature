@agentic-sdlc @dotnet10 @controllers @single-file
Feature: Products Controller Endpoint (.NET 10 Single-File Prototype)
  As an API consumer
  I want to manage mock products via an ASP.NET Core Controller
  So that I can test CRUD operations without database dependencies

  # Technical & Architectural Constraints for AI Agents:
  # - Framework: .NET 10 Web API using MVC Controllers ([ApiController], ControllerBase)
  # - Structure: Single-file prototype (Controllers/ProductsController.cs) containing Controller, DTOs/Records, and static in-memory mock list
  # - Testing: Generate xUnit tests directly instantiating ProductsController and asserting ActionResult<T> responses

  Background:
    Given the "ProductsController" is initialized with a static in-memory list of mock products:

      | Id | Name               | Category    | Price | InStock |
      | 1  | Wireless Mouse     | Electronics | 29.99 | true    |
      | 2  | Mechanical Keybd   | Electronics | 89.50 | true    |
      | 3  | Ergonomic Stand    | Office      | 45.00 | false   |

  @get-all
  Scenario: Retrieve all mock products
    When a "GET" request is sent to "/api/products"
    Then the HTTP response status code should be 200
    And the response body should return a JSON array of 3 products
    And the first product should match:
      """json
      {
        "id": 1,
        "name": "Wireless Mouse",
        "category": "Electronics",
        "price": 29.99,
        "inStock": true
      }
      """

  @get-by-id
  Scenario: Retrieve a mock product by valid ID
    When a "GET" request is sent to "/api/products/2"
    Then the HTTP response status code should be 200
    And the response body should match:
      """json
      {
        "id": 2,
        "name": "Mechanical Keybd",
        "category": "Electronics",
        "price": 89.50,
        "inStock": true
      }
      """

  @get-not-found
  Scenario: Return 404 when product ID does not exist
    When a "GET" request is sent to "/api/products/999"
    Then the HTTP response status code should be 404
    And the response should return a ProblemDetails object with title "Product Not Found"

  @post-create
  Scenario: Add a new product to the static mock list
    When a "POST" request is sent to "/api/products" with JSON payload:
      """json
      {
        "name": "USB-C Dock",
        "category": "Electronics",
        "price": 79.99,
        "inStock": true
      }
      """
    Then the HTTP response status code should be 201
    And the "Location" header should point to "/api/products/4"
    And the response body should return the newly created product with "id" equal to 4

  @post-validation
  Scenario: Reject invalid product creation request
    When a "POST" request is sent to "/api/products" with JSON payload:
      """json
      {
        "name": "",
        "category": "Electronics",
        "price": -5.00,
        "inStock": true
      }
      """
    Then the HTTP response status code should be 400
    And the response should return validation errors for "Name" and "Price"

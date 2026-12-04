Feature: Order Discount Calculator
  As an e-commerce customer
  I want to receive a loyalty discount on large orders
  So that I am rewarded for higher purchase amounts

  Scenario: Apply 10 percent discount for orders over 100
    Given a customer has a cart total of 150
    When the discount is calculated
    Then the final payable amount should be 135
    And the applied discount percentage should be 10

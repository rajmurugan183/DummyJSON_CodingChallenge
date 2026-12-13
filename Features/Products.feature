@Products
Feature: Products

  @Smoke @Regression
  Scenario: Validate the price of iPhone 13 Pro
    When I search products for "iPhone 13 Pro"
    Then the response status code should be 200
    And the first product title should be "iPhone 13 Pro"
    And the first product price should be 1099.99

  @Regression
  Scenario: Check the 15th product using pagination
    When I request products with limit 1 and skip 14 selecting "id,title,price"
    Then the response status code should be 200
    And the response should contain exactly 1 product
    And the product id should be 15
    And the product title should not be empty
    And the product price should be greater than 0

  @Regression
  Scenario: Update the title of product 121
    When I update product 121 with title "Updated Title"
    Then the response status code should be 200
    And the response product title should be "Updated Title"


  @Schema @Regression
  Scenario: Product search response matches the schema
    When I search products for "iPhone 13 Pro"
    Then the response status code should be 200
    And the response should match the "products" schema
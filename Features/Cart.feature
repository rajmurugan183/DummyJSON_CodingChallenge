@Cart
Feature: Cart

  @Smoke @Regression
  Scenario: Add 5 products to a cart and validate the total discount percentage
    When I add a cart for user 1 with the following products
      | id | quantity |
      | 1  | 1        |
      | 2  | 2        |
      | 3  | 1        |
      | 4  | 3        |
      | 5  | 1        |
    Then the response status code should be 201
    And the cart should contain 5 products
    And the total discount percentage should match the product discounts

  @Regression
  Scenario: Delete a cart
    When I delete cart 1
    Then the response status code should be 200
    And the cart should be marked as deleted


   @Schema @Regression
   Scenario: Add cart response matches the schema
    When I add a cart for user 1 with the following products
      | id | quantity |
      | 1  | 1        |
    Then the response status code should be 201
    And the response should match the "cart" schema
@carts
Feature: Cart management
  As an API consumer
  I want to create and delete carts
  So that cart information and discounts are processed correctly

  @CART-01
  Scenario: Create a cart and validate product discounts
    Given five products with known prices and discounts
    When I create a cart containing those products
    Then the response status should be 201
    And the cart should contain the requested products
    And the cart discount calculations should be correct

  @CART-02
  Scenario: Delete an existing cart
    Given an existing cart
    When I delete the cart
    Then the response status should be 200
    And the cart should be marked as deleted
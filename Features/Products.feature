@products
Feature: Product management
  As an API consumer
  I want to retrieve and update products
  So that product information is processed correctly

  @PROD-01
  Scenario: Verify the price of the iPhone 13 Pro
    When I search for the iPhone 13 Pro
    Then the response status should be 200
    And the iPhone 13 Pro should have the expected price

  @PROD-02
  Scenario: Retrieve only the fifteenth product using pagination
    Given the first fifteen products are available
    When I retrieve the fifteenth product using pagination
    Then the response status should be 200
    And only the expected fifteenth product should be returned

  @PROD-03
  Scenario: Update the title of product 121
    Given a product title update request
    When I submit the product title update
    Then the response status should be 200
    And the returned product should contain the updated title
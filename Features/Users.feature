@users
Feature: User management
  As an API consumer
  I want to retrieve and create users
  So that user information is processed correctly

  @USER-01
  Scenario: Retrieve all users with red hair
    Given the complete users dataset is available
    When I filter users by hair colour "Red"
    Then the response status should be 200
    And the returned users should match the expected filtered users

  @USER-02
  Scenario: Create a new user with personal and address details
    Given a valid new user request
    When I submit the new user request
    Then the response status should be 201
    And the created user should match the submitted details
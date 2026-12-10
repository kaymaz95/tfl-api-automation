@authentication
Feature: User authentication
  As an API consumer
  I want to authenticate and retrieve my identity
  So that I can securely access protected resources

  @AUTH-01
  Scenario: Authenticate a valid user
    Given a user with valid credentials
    When the user authenticates
    Then the response status should be 200
    And a non-empty access token should be returned

  @AUTH-02
  Scenario: Retrieve the authenticated user's identity
    Given a user has authenticated successfully
    When the user requests their authenticated identity
    Then the response status should be 200
    And the returned identity should match the expected user
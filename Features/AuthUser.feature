@AuthUser
Feature: Auth
  @Smoke @Regression
  Scenario: Authenticate user and validate current user
    Given I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And the user id should be 1
    And the user first name should be "emilys"
    
    @Regression
  Scenario: Authenticate user and store the access token
    Given I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And the access token should be stored
    And the access token should be string format

   @Schema @Regression
   Scenario: Validate the login response against the JSON schema
    Given I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And the response should match the "login" schema

 

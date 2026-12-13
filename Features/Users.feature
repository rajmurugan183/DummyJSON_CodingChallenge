@Users
Feature: Users

  @Smoke
  Scenario: Create a new user and validate the response Body
    Given I have the following user details
    | FirstName | LastName | Age | Gender |HairColour | Type    | Address        | City         | State  | StateCode | PostCode |Country       |
    | Raj       | Murugan  | 34 |  male   | Black     | straight| 49 Albert Road | West Drayton | London | LD        |  Ub7 8FD |United Kingdom|
    When I add the user
    Then the response status code should be 201
    And the response should contain the user details

  @Regression
  Scenario: Scehma validations for Add User API
    Given I have the following user details
    | FirstName | LastName | Age | Gender |HairColour | Type    | Address        | City         | State  | StateCode | PostCode |Country       |
    | Raj       | Murugan  | 34 |  male   | Black     | straight| 49 Albert Road | West Drayton | London | LD        |  Ub7 8FD |United Kingdom|
    When I add the user
    Then the response should match the "addUser" schema 
    
   @Schema @Regression
   Scenario: Verify the count for users have red hair
    When I search for users with hair colour "Red"
    Then the response status code should be 200
    And the total should match the number of users returned
    And every returned user should have "Red" hair
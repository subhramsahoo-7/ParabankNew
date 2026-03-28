Feature: Login Functionality

@login
Scenario: Login with empty password
  Given I navigate to the login page
  When I leave the login username field empty
  And I leave the password field empty
  And I click the login button
  Then I should see login error "Password is required."

@login
Scenario: Login with invalid credentials
  Given I navigate to the login page
  When I enter invalid username and password
  Then I should see login error "The username and password could not be verified."

@login
Scenario: Successful login
  Given I navigate to the login page
  When I enter valid username and password
  Then I should see the login account overview page
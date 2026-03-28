Feature: Registration Functionality

@register
Scenario: Registration with existing username
  Given I navigate to the registration page
  When I enter an already registered username
  And I click the register button
  Then I should see register error "This username already exists."

@register
Scenario: Registration with missing username
  Given I navigate to the registration page
  When I leave the registration username field empty
  And I click the register button
  Then I should see register error "Username is required."

@register
Scenario: Successful registration
  Given I navigate to the registration page
  When I enter valid registration details
  Then I should see the registration account overview page
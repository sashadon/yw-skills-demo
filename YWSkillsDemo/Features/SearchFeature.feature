Feature: DuckDuckGo Search
  As a user
  I want to search on DuckDuckGo
  So that I can find information online

  Scenario: Search for a term on DuckDuckGo
    Given I navigate to the DuckDuckGo home page
    When I search for "test automation"
    Then the search results should display
    And the page title should contain "test automation"

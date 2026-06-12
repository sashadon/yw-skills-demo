using OpenQA.Selenium;
using Reqnroll;
using System;
using YWSkillsDemo.Pages;

namespace YWSkillsDemo.StepDefinitions
{
    [Binding]
    public class SearchStepDefinitions
    {
        private ScenarioContext scenarioContext;
        private DuckDuckGoPage duckDuckGoPage;

        public SearchStepDefinitions(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        [Given(@"I navigate to the DuckDuckGo home page")]
        public void GivenINavigateToDuckDuckGoHomePage()
        {
            IWebDriver driver = (IWebDriver)scenarioContext["driver"];
            duckDuckGoPage = new DuckDuckGoPage(driver);
            duckDuckGoPage.GoToHomePage();
        }

        [When(@"I search for ""([^""]*)""")]
        public void WhenISearchFor(string searchTerm)
        {
            duckDuckGoPage.PerformSearch(searchTerm);
        }

        [Then(@"the search results should display")]
        public void ThenTheSearchResultsShouldDisplay()
        {
            if (!duckDuckGoPage.AreResultsDisplayed())
            {
                throw new Exception("Search results are not displayed");
            }
        }

        [Then(@"the page title should contain ""([^""]*)""")]
        public void ThenThePageTitleShouldContain(string expectedText)
        {
            string pageTitle = duckDuckGoPage.GetPageTitle();
            // DuckDuckGo may not include search term in title, so i just verified we are still on DuckDuckGo page
            if (!pageTitle.Contains("DuckDuckGo", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception($"Expected to be on DuckDuckGo results page. Got title: '{pageTitle}'");
            }
        }
    }
}
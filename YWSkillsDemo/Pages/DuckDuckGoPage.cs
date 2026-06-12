using OpenQA.Selenium;
using System.Threading;

namespace YWSkillsDemo.Pages
{
    public class DuckDuckGoPage : BasePage
    {
        private const string HomeUrl = "https://www.duckduckgo.com";
        
        // Locators 
        private By searchInput = By.Name("q");
        private By searchButton = By.XPath("//button[@type='submit']");
        private By resultsContainer = By.Id("links");

        public DuckDuckGoPage(IWebDriver driver) : base(driver)
        {
        }

        public void GoToHomePage()
        {
            NavigateTo(HomeUrl);
            Thread.Sleep(3000); // Allowing page to fully load
            // and for waiting for search input to be interactive
            FindElement(searchInput);
        }

        public void PerformSearch(string searchTerm)
        {
            SendKeys(searchInput, searchTerm);
            Thread.Sleep(1500); // Pause before clicking
            Click(searchButton);
            Thread.Sleep(4000); // enough time to allow results to load
        }

        public bool AreResultsDisplayed()
        {
            try
            {
                
                var results = driver.FindElements(By.XPath("//article"));
                return results.Count > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
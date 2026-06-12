using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace YWSkillsDemo.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            this.wait.PollingInterval = TimeSpan.FromMilliseconds(500);
        }

        public void NavigateTo(string url)
        {
            driver.Navigate().GoToUrl(url);
        }

        protected IWebElement FindElement(By locator)
        {
            try
            {
                return wait.Until(d => d.FindElement(locator));
            }
            catch (TimeoutException)
            {
                throw new Exception($"Element not found: {locator}");
            }
        }

        protected void Click(By locator)
        {
            try
            {
                IWebElement element = FindElement(locator);
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
                Thread.Sleep(500);
                element.Click();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to click: {locator}. {ex.Message}");
            }
        }

        protected void SendKeys(By locator, string text)
        {
            try
            {
                IWebElement element = FindElement(locator);
                element.Clear();
                Thread.Sleep(300);
                element.SendKeys(text);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to type in: {locator}. {ex.Message}");
            }
        }

        public string GetPageTitle()
        {
            return driver.Title;
        }
    }
}
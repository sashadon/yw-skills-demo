using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using Reqnroll;
using System;
using YWSkillsDemo.Pages;

namespace YWSkillsDemo.Hooks
{
    [Binding]
    public class TestHooks
    {
        private IWebDriver driver;
        public ScenarioContext scenarioContext;

        public TestHooks(ScenarioContext scenarioContext)
        {
            this.scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public void SetUp()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            scenarioContext["driver"] = driver;
        }

        [AfterScenario]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
            }
        }
    }
}
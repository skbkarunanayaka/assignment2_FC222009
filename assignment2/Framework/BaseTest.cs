using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02_UIAutomation.Framework
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver = null!;
        protected WebDriverWait Wait = null!;

        protected const string BaseUrl = "https://uitestingplayground.com";

        [SetUp]
        public void SetUp()
        {
            Driver = DriverFactory.CreateChrome();

            // Keep this small; we rely on explicit waits.
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(0);

            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
        }

        protected void Open(string relativePath)
        {
            Driver.Navigate().GoToUrl(BaseUrl + relativePath);

            WaitForDocumentReady();

            // Ensure body exists (page rendered)
            Wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));
        }

        protected void WaitForDocumentReady()
        {
            var js = (IJavaScriptExecutor)Driver;
            Wait.Until(_ => js.ExecuteScript("return document.readyState")?.ToString() == "complete");
        }

        [TearDown]
        public void TearDown()
        {
            try { Driver.Quit(); } catch { /* ignore */ }
        }
    }
}

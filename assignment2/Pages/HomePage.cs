using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class HomePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public HomePage(IWebDriver driver, WebDriverWait wait)
        {
            _driver = driver;
            _wait = wait;
        }

        private void GoToByHref(string relativePath)
        {
            // Example relativePath: "/textinput"
            var by = By.CssSelector($"a[href='{relativePath}']");
            var link = _wait.Until(ExpectedConditions.ElementToBeClickable(by));
            link.Click();
        }

        public void GoToTextInput() => GoToByHref("/textinput");
        public void GoToSampleApp() => GoToByHref("/sampleapp");
        public void GoToClientSideDelay() => GoToByHref("/clientdelay");
        public void GoToAlerts() => GoToByHref("/alerts");
    }
}

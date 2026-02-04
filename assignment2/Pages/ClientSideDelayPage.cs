using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class ClientSideDelayPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private readonly By _ajaxButtonBy = By.Id("ajaxButton");
        private readonly By _resultBy = By.CssSelector("#content p");

        public ClientSideDelayPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
        }

        public bool WaitForLoaded()
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementIsVisible(_ajaxButtonBy));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void ClickButton()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(_ajaxButtonBy)).Click();
        }

        public void WaitForResult()
        {
            _wait.Until(ExpectedConditions.ElementIsVisible(_resultBy));
        }

        public string ResultText()
        {
            return _driver.FindElement(_resultBy).Text;
        }
    }
}

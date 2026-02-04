using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class TextInputPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private readonly By _inputBy = By.Id("newButtonName");
        private readonly By _buttonBy = By.Id("updatingButton");

        public TextInputPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        // Wait-based load check (IMPORTANT)
        public bool WaitForLoaded()
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementIsVisible(_inputBy));
                _wait.Until(ExpectedConditions.ElementIsVisible(_buttonBy));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void EnterText(string text)
        {
            var input = _wait.Until(ExpectedConditions.ElementIsVisible(_inputBy));
            input.Clear();
            input.SendKeys(text);
        }

        public void ClickButton()
        {
            _wait.Until(ExpectedConditions.ElementToBeClickable(_buttonBy)).Click();
        }

        public string ButtonText()
        {
            return _wait.Until(ExpectedConditions.ElementIsVisible(_buttonBy)).Text;
        }

        public void WaitUntilButtonTextIs(string expectedText)
        {
            _wait.Until(d => d.FindElement(_buttonBy).Text == expectedText);
        }
    }
}

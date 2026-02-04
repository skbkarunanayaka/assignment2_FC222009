using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class AlertsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        private readonly By _alertBtnBy = By.Id("alertButton");
        private readonly By _confirmBtnBy = By.Id("confirmButton");
        private readonly By _promptBtnBy = By.Id("promptButton");

        public AlertsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
        }

        public bool WaitForLoaded()
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementIsVisible(_alertBtnBy));
                _wait.Until(ExpectedConditions.ElementIsVisible(_confirmBtnBy));
                _wait.Until(ExpectedConditions.ElementIsVisible(_promptBtnBy));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void ClickAlert() => _wait.Until(ExpectedConditions.ElementToBeClickable(_alertBtnBy)).Click();
        public void ClickConfirm() => _wait.Until(ExpectedConditions.ElementToBeClickable(_confirmBtnBy)).Click();
        public void ClickPrompt() => _wait.Until(ExpectedConditions.ElementToBeClickable(_promptBtnBy)).Click();

        private IAlert WaitForAlert()
        {
            _wait.Until(ExpectedConditions.AlertIsPresent());
            return _driver.SwitchTo().Alert();
        }

        public string AlertText()
        {
            return WaitForAlert().Text ?? string.Empty;
        }

        public void Accept() => WaitForAlert().Accept();
        public void Dismiss() => WaitForAlert().Dismiss();

        public void SendKeys(string text)
        {
            var alert = WaitForAlert();
            alert.SendKeys(text);
        }
    }
}

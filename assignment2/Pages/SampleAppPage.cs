using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace CSE2522_Assignment02_UIAutomation.Pages
{
    public class SampleAppPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Inputs (multiple fallback locators)
        private readonly By[] _userBys = {
            By.Name("UserName"),
            By.Name("username"),
            By.Id("username"),
            By.CssSelector("input[type='text']")
        };

        private readonly By[] _passBys = {
            By.Name("Password"),
            By.Name("password"),
            By.Id("password"),
            By.CssSelector("input[type='password']")
        };

        private readonly By[] _loginBys = {
            By.Id("login"),
            By.CssSelector("button#login"),
            By.CssSelector("button[type='submit']"),
            By.CssSelector("button")
        };

        // ✅ Status label (very important) — try several known options
        private readonly By[] _statusBys = {
            By.Id("status"),
            By.Id("loginstatus"),
            By.CssSelector("#status"),
            By.CssSelector("#loginstatus"),
            By.CssSelector("label#status"),
            By.CssSelector("label#loginstatus"),
            By.CssSelector(".status"),
            By.CssSelector("p#status"),
            By.CssSelector("p#loginstatus")
        };

        public SampleAppPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(25));
        }

        private IWebElement FindFirstExisting(By[] locators)
        {
            foreach (var by in locators)
            {
                var els = _driver.FindElements(by);
                if (els.Count > 0)
                    return els[0];
            }
            throw new NoSuchElementException("Element not found using provided locators.");
        }

        public bool WaitForLoaded()
        {
            try
            {
                _wait.Until(ExpectedConditions.ElementExists(By.TagName("body")));
                _wait.Until(_ => AnyExists(_userBys));
                _wait.Until(_ => AnyExists(_passBys));
                _wait.Until(_ => AnyExists(_loginBys));
                // status might exist after login, so don't require it here
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool AnyExists(By[] locators)
        {
            foreach (var by in locators)
                if (_driver.FindElements(by).Count > 0) return true;
            return false;
        }

        public void Login(string user, string pass)
        {
            var userBox = FindFirstExisting(_userBys);
            var passBox = FindFirstExisting(_passBys);
            var loginBtn = FindFirstExisting(_loginBys);

            _wait.Until(ExpectedConditions.ElementToBeClickable(userBox));
            userBox.Clear();
            userBox.SendKeys(user);

            passBox.Clear();
            passBox.SendKeys(pass);

            _wait.Until(ExpectedConditions.ElementToBeClickable(loginBtn));
            loginBtn.Click();
        }

        // ✅ Read status safely
        public string StatusText()
        {
            foreach (var by in _statusBys)
            {
                var els = _driver.FindElements(by);
                if (els.Count > 0)
                    return els[0].Text ?? string.Empty;
            }

            // If status element isn't found, return page source hint (small) for debugging
            return string.Empty;
        }

        // ✅ Wait until status text changes (more reliable than waiting for a word)
        public void WaitUntilStatusChanges(string before)
        {
            _wait.Until(_ =>
            {
                var now = StatusText().Trim();
                return !string.IsNullOrWhiteSpace(now) && now != before.Trim();
            });
        }

        // ✅ Optional helper: wait until status becomes non-empty
        public void WaitUntilStatusNotEmpty()
        {
            _wait.Until(_ => !string.IsNullOrWhiteSpace(StatusText()));
        }
    }
}

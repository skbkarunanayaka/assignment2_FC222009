using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CSE2522_Assignment02_UIAutomation.Framework
{
    public static class DriverFactory
    {
        public static IWebDriver CreateChrome()
        {
            var options = new ChromeOptions();
            options.AddArgument("start-maximized");

            return new ChromeDriver(options);
        }
    }
}

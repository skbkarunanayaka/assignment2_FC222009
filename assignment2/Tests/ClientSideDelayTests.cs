using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Framework;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [Test]
        [Description("TC003_1 - Client Side Delay - Verificaiton of the page")]
        public void TC003_1_VerifyClientSideDelay()
        {
            Open("/clientdelay");

            var page = new ClientSideDelayPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "Client Side Delay page not loaded.");

            page.ClickButton();
            page.WaitForResult();

            Assert.That(page.ResultText(), Does.Contain("Data calculated on the client side"));
        }
    }
}

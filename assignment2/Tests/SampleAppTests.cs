using NUnit.Framework;
using NUnit.Framework.Legacy;
using CSE2522_Assignment02_UIAutomation.Framework;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [Test]
        [Description("TC002_1 - Sample App - Verification of the sample app page")]
        public void TC002_1_VerifySampleAppPage()
        {
            Open("/sampleapp");

            var page = new SampleAppPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "SampleApp page not loaded.");
        }

        [Test]
        [Description("TC002_2 - Sample App - Verification of a successful login")]
        public void TC002_2_SuccessfulLogin()
        {
            Open("/sampleapp");

            var page = new SampleAppPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "SampleApp page not loaded.");

            // capture status before clicking login (often "UserName" or empty)
            var before = page.StatusText();

            page.Login("Tester", "pwd");

            // wait for status to update
            page.WaitUntilStatusChanges(before);

            var after = page.StatusText();
            // success message usually contains "Welcome"
            StringAssert.Contains("Welcome", after);
        }

        [Test]
        [Description("TC002_3 - Sample App - Verification of an unsuccessful login")]
        public void TC002_3_UnsuccessfulLogin()
        {
            Open("/sampleapp");

            var page = new SampleAppPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "SampleApp page not loaded.");

            var before = page.StatusText();

            page.Login("Tester", "wrongpwd");

            page.WaitUntilStatusChanges(before);

            var after = page.StatusText();
            // failure message usually contains "Invalid"
            StringAssert.Contains("Invalid", after);
        }
    }
}

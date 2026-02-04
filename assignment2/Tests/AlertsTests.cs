using NUnit.Framework;
using NUnit.Framework.Legacy;
using CSE2522_Assignment02_UIAutomation.Framework;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [Test]
        [Description("TC004_1 - Alerts - Verification of the Alerts page")]
        public void TC004_1_VerifyAlertsPage()
        {
            Open("/alerts");

            var page = new AlertsPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "Alerts page not loaded.");
        }

        [Test]
        [Description("TC004_2 - Alerts - Verification of the Alert text")]
        public void TC004_2_VerifyAlertText()
        {
            Open("/alerts");

            var page = new AlertsPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "Alerts page not loaded.");

            page.ClickAlert();

            var text = page.AlertText().ToLower();
            Assert.That(text, Does.Contain("working day"));

            page.Accept();
        }

        [Test]
        [Description("TC004_3 - Alerts - Verification of the Alert text depneding on the first alert")]
        public void TC004_3_VerifyConfirmYesNo()
        {
            Open("/alerts");

            var page = new AlertsPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "Alerts page not loaded.");

            // YES flow
            page.ClickConfirm();

            var first = page.AlertText().ToLower();
            Assert.That(first, Does.Contain("do you agree"), $"Unexpected confirm text: {first}");
            page.Accept();

            Assert.That(page.AlertText().Trim().ToLower(), Is.EqualTo("yes"));
            page.Accept();

            // NO flow
            page.ClickConfirm();

            var first2 = page.AlertText().ToLower();
            Assert.That(first2, Does.Contain("do you agree"), $"Unexpected confirm text: {first2}");
            page.Dismiss();

            Assert.That(page.AlertText().Trim().ToLower(), Is.EqualTo("no"));
            page.Accept();
        }

        [Test]
        [Description("TC004_4 - Alerts - Verification of the Alert prompt")]
        public void TC004_4_VerifyPrompt()
        {
            Open("/alerts");

            var page = new AlertsPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "Alerts page not loaded.");

            // Accept with input
            page.ClickPrompt();

            string name = "Sachintha";
            page.SendKeys(name);
            page.Accept();

            var afterAccept = page.AlertText().ToLower();
            Assert.That(afterAccept, Does.Contain("user value"));
            Assert.That(afterAccept, Does.Contain(name.ToLower()));
            page.Accept();

            // Dismiss with input
            page.ClickPrompt();
            page.SendKeys("X");
            page.Dismiss();

            var afterDismiss = page.AlertText().ToLower();
            Assert.That(afterDismiss, Does.Contain("no answer"));
            page.Accept();
        }
    }
}

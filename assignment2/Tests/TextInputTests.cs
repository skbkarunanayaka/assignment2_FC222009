using NUnit.Framework;
using CSE2522_Assignment02_UIAutomation.Framework;
using CSE2522_Assignment02_UIAutomation.Pages;

namespace CSE2522_Assignment02_UIAutomation.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [Test]
        [Description("TC001_1 - Text Input - Verificaiton of the page")]
        public void TC001_1_TextInput_Verification()
        {
            Open("/textinput");

            var page = new TextInputPage(Driver);
            Assert.That(page.WaitForLoaded(), Is.True, "TextInput page not loaded properly.");

            string text = "Hello123";
            page.EnterText(text);
            page.ClickButton();

            page.WaitUntilButtonTextIs(text);
            Assert.That(page.ButtonText(), Is.EqualTo(text));
        }
    }
}

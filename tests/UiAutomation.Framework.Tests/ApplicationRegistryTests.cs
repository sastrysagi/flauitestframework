using NUnit.Framework;
using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;

namespace UiAutomation.Framework.Tests
{
    [TestFixture]
    public class ApplicationRegistryTests
    {
        [Test]
        public void Get_Should_Return_Registered_Profile()
        {
            var registry = new ApplicationRegistry();
            registry.Register(new ApplicationProfile("Legacy", @"C:\Legacy.exe", "Legacy", AutomationEngine.UIA2));

            var result = registry.Get("Legacy");

            Assert.That(result.ApplicationKey, Is.EqualTo("Legacy"));
            Assert.That(result.AutomationEngine, Is.EqualTo(AutomationEngine.UIA2));
        }
    }
}

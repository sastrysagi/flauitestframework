using NUnit.Framework;
using UiAutomation.Framework.Samples.RenewedAdapter.CustomerMaintenance;

namespace UiAutomation.Framework.Tests
{
    [TestFixture]
    public class CustomerMaintenanceAdapterFactoryTests
    {
        [Test]
        public void CreateFieldMap_Should_Return_Legacy_Map()
        {
            var factory = new CustomerMaintenanceAdapterFactory();

            var map = factory.CreateFieldMap("Legacy");

            Assert.That(map.GetType().Name, Is.EqualTo("LegacyCustomerMaintenanceFieldMap"));
        }

        [Test]
        public void CreateFieldMap_Should_Return_Renewed_Map()
        {
            var factory = new CustomerMaintenanceAdapterFactory();

            var map = factory.CreateFieldMap("Renewed");

            Assert.That(map.GetType().Name, Is.EqualTo("RenewedCustomerMaintenanceFieldMap"));
        }
    }
}

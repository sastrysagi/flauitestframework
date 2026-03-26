using Moq;
using NUnit.Framework;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;

namespace UiAutomation.Framework.Tests
{
    [TestFixture]
    public class CustomerMaintenanceWorkflowTests
    {
        [Test]
        public void CreateCustomer_Should_Use_Screen_In_Order()
        {
            var screen = new Mock<ICustomerMaintenanceScreen>(MockBehavior.Strict);
            var sequence = new MockSequence();

            screen.InSequence(sequence).Setup(x => x.EnterCustomerCode("C1001"));
            screen.InSequence(sequence).Setup(x => x.EnterCustomerName("Contoso"));
            screen.InSequence(sequence).Setup(x => x.SelectStatus("Active"));
            screen.InSequence(sequence).Setup(x => x.Save());

            var workflow = new CustomerMaintenanceWorkflow(screen.Object);

            workflow.CreateCustomer("C1001", "Contoso", "Active");

            screen.VerifyAll();
        }
    }
}

using UiAutomation.Framework.Core.Workflow;

namespace UiAutomation.Framework.Samples.Contracts.CustomerMaintenance
{
    public sealed class CustomerMaintenanceWorkflow : WorkflowBase
    {
        private readonly ICustomerMaintenanceScreen _screen;

        public CustomerMaintenanceWorkflow(ICustomerMaintenanceScreen screen)
        {
            EnsureNotNull(screen, nameof(screen));
            _screen = screen;
        }

        public void CreateCustomer(string customerCode, string customerName, string status)
        {
            _screen.EnterCustomerCode(customerCode);
            _screen.EnterCustomerName(customerName);
            _screen.SelectStatus(status);
            _screen.Save();
        }
    }
}

using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;

namespace UiAutomation.Framework.Samples.RenewedAdapter.CustomerMaintenance
{
    public sealed class RenewedCustomerMaintenanceFieldMap : DictionaryFieldMap
    {
        public RenewedCustomerMaintenanceFieldMap()
        {
            Register(CustomerMaintenanceKeys.CustomerCode,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("CustomerCodeTextBox"),
                    SelectorCandidate.ByName("Customer Code")));

            Register(CustomerMaintenanceKeys.CustomerName,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("CustomerNameTextBox"),
                    SelectorCandidate.ByName("Customer Name")));

            Register(CustomerMaintenanceKeys.Status,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("CustomerStatusComboBox"),
                    SelectorCandidate.ByName("Status")));

            Register(CustomerMaintenanceKeys.Save,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("SaveCustomerButton"),
                    SelectorCandidate.ByName("Save")));

            Register(CustomerMaintenanceKeys.StatusMessage,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("StatusBannerText"),
                    SelectorCandidate.ByName("Saved successfully")));
        }
    }
}

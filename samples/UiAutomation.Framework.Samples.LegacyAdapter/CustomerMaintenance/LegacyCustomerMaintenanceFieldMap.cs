using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;

namespace UiAutomation.Framework.Samples.LegacyAdapter.CustomerMaintenance
{
    public sealed class LegacyCustomerMaintenanceFieldMap : DictionaryFieldMap
    {
        public LegacyCustomerMaintenanceFieldMap()
        {
            Register(CustomerMaintenanceKeys.CustomerCode,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("txtCustomerCode"),
                    SelectorCandidate.ByName("Customer Code")));

            Register(CustomerMaintenanceKeys.CustomerName,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("txtCustomerName"),
                    SelectorCandidate.ByName("Customer Name")));

            Register(CustomerMaintenanceKeys.Status,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("cmbStatus"),
                    SelectorCandidate.ByName("Status")));

            Register(CustomerMaintenanceKeys.Save,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("btnSave"),
                    SelectorCandidate.ByName("Save")));

            Register(CustomerMaintenanceKeys.StatusMessage,
                SelectorDefinition.Create(
                    SelectorCandidate.ByAutomationId("lblMessage"),
                    SelectorCandidate.ByName("Saved successfully")));
        }
    }
}

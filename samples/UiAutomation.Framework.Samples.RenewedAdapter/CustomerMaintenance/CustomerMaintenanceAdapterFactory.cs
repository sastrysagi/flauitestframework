using System;
using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;
using UiAutomation.Framework.Samples.LegacyAdapter.CustomerMaintenance;

namespace UiAutomation.Framework.Samples.RenewedAdapter.CustomerMaintenance
{
    public sealed class CustomerMaintenanceAdapterFactory
    {
        public ICustomerMaintenanceScreen Create(string applicationKey, IElementResolver resolver, IUiElementAdapterFactory adapterFactory, object root)
        {
            if (string.Equals(applicationKey, "Legacy", StringComparison.OrdinalIgnoreCase))
            {
                return new LegacyCustomerMaintenanceScreen(resolver, adapterFactory, root);
            }

            if (string.Equals(applicationKey, "Renewed", StringComparison.OrdinalIgnoreCase))
            {
                return new RenewedCustomerMaintenanceScreen(resolver, adapterFactory, root);
            }

            throw new NotSupportedException($"No customer maintenance adapter is registered for '{applicationKey}'.");
        }

        public IFieldMap CreateFieldMap(string applicationKey)
        {
            if (string.Equals(applicationKey, "Legacy", StringComparison.OrdinalIgnoreCase))
            {
                return new LegacyCustomerMaintenanceFieldMap();
            }

            if (string.Equals(applicationKey, "Renewed", StringComparison.OrdinalIgnoreCase))
            {
                return new RenewedCustomerMaintenanceFieldMap();
            }

            throw new NotSupportedException($"No field map is registered for '{applicationKey}'.");
        }
    }
}

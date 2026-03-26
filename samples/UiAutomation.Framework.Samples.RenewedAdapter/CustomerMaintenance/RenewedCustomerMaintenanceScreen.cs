using System;
using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;

namespace UiAutomation.Framework.Samples.RenewedAdapter.CustomerMaintenance
{
    public sealed class RenewedCustomerMaintenanceScreen : ICustomerMaintenanceScreen
    {
        private readonly TypedElementAccessor _accessor;

        public RenewedCustomerMaintenanceScreen(IElementResolver resolver, IUiElementAdapterFactory adapterFactory, object root)
        {
            if (resolver == null) throw new ArgumentNullException(nameof(resolver));
            if (adapterFactory == null) throw new ArgumentNullException(nameof(adapterFactory));
            if (root == null) throw new ArgumentNullException(nameof(root));

            _accessor = new TypedElementAccessor(resolver, adapterFactory, root);
        }

        public void EnterCustomerCode(string value)
        {
            _accessor.Get(CustomerMaintenanceKeys.CustomerCode).EnterText(value);
        }

        public void EnterCustomerName(string value)
        {
            _accessor.Get(CustomerMaintenanceKeys.CustomerName).EnterText(value);
        }

        public void SelectStatus(string value)
        {
            _accessor.Get(CustomerMaintenanceKeys.Status).Select(value);
        }

        public void Save()
        {
            _accessor.Get(CustomerMaintenanceKeys.Save).Click();
        }

        public string ReadStatusMessage()
        {
            return _accessor.Get(CustomerMaintenanceKeys.StatusMessage).ReadText();
        }
    }
}

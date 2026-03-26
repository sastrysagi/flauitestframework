namespace UiAutomation.Framework.Samples.Contracts.CustomerMaintenance
{
    public interface ICustomerMaintenanceScreen
    {
        void EnterCustomerCode(string value);

        void EnterCustomerName(string value);

        void SelectStatus(string value);

        void Save();

        string ReadStatusMessage();
    }
}

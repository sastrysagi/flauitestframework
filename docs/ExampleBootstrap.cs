using UiAutomation.Framework.Abstractions.Automation;
using UiAutomation.Framework.Core.Automation;
using UiAutomation.Framework.FlaUI.Automation;
using UiAutomation.Framework.Samples.Contracts.CustomerMaintenance;
using UiAutomation.Framework.Samples.RenewedAdapter.CustomerMaintenance;

namespace UiAutomation.Framework.Docs
{
    public static class ExampleBootstrap
    {
        public static CustomerMaintenanceWorkflow CreateWorkflow(string applicationKey)
        {
            var registry = new ApplicationRegistry();
            registry.Register(new ApplicationProfile("Legacy", @"C:\Apps\LegacyApp.exe", "Legacy Customer Management", AutomationEngine.UIA2));
            registry.Register(new ApplicationProfile("Renewed", @"C:\Apps\RenewedApp.exe", "Renewed Customer Management", AutomationEngine.UIA3));

            var profile = registry.Get(applicationKey);

            IApplicationSessionFactory sessionFactory = new FlaUiApplicationSessionFactory();
            var session = sessionFactory.Create(profile);
            session.Launch();

            var adapterFactory = new CustomerMaintenanceAdapterFactory();
            var fieldMap = adapterFactory.CreateFieldMap(applicationKey);

            IElementResolver resolver = new FlaUiElementResolver(fieldMap, new DefaultWaitPolicy());
            var screen = adapterFactory.Create(applicationKey, resolver, new FlaUiElementAdapterFactory(), session.MainWindow);

            return new CustomerMaintenanceWorkflow(screen);
        }
    }

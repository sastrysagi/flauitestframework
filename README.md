# UiAutomationFramework

An extendable Windows UI automation framework for **legacy and renewed desktop applications** using **C#**, **.NET Framework 4.8**, **FlaUI**, **NUnit**, and **Moq**.

The framework is designed for exactly this use case:

- you have **two applications that implement the same business functionality**
- one is a **legacy app** (for example VB/WinForms)
- one is a **renewed app** (for example C#/.NET Framework/WPF or WinForms)
- the **business flow stays the same**
- but the **UI structure, automation ids, names, or lookup strategy may vary**

The framework keeps those concerns separate so you can reuse the same tests and workflows across both applications.

## What this solution gives you

- A **contract-first** automation model
- Logical element keys instead of hardcoded selectors in tests
- Per-application **field maps**
- Per-application **screen adapters**
- Shared **workflow layer**
- Shared **session / factory / retry / resolution** infrastructure
- Sample NUnit tests
- Moq-based unit tests for framework components

## Solution structure

```text
UiAutomationFramework.sln
├── src
│   ├── UiAutomation.Framework.Abstractions
│   ├── UiAutomation.Framework.Core
│   └── UiAutomation.Framework.FlaUI
├── samples
│   ├── UiAutomation.Framework.Samples.Contracts
│   ├── UiAutomation.Framework.Samples.LegacyAdapter
│   └── UiAutomation.Framework.Samples.RenewedAdapter
└── tests
    └── UiAutomation.Framework.Tests
```

### Project purpose

- **Abstractions**  
  Core contracts such as sessions, selectors, field maps, workflows, and UI elements.

- **Core**  
  Framework implementation that is independent of FlaUI: registry, factories, retry policy, app profile, workflow base classes.

- **FlaUI**  
  FlaUI-specific session and resolver implementation. This is the only layer that knows how to talk to FlaUI.

- **Samples.Contracts**  
  Example business contracts and workflows. This simulates your application functionality.

- **Samples.LegacyAdapter**  
  Example adapter and field map for the legacy application.

- **Samples.RenewedAdapter**  
  Example adapter and field map for the renewed application.

- **Tests**  
  NUnit + Moq examples that validate the framework and show how to extend it.

## Architecture

```text
Test
 -> Workflow
   -> Screen Contract
     -> App-specific Screen Adapter
       -> Element Resolver
         -> App-specific Field Map
           -> FlaUI
```

### Stable layer
These parts should remain stable even when UI changes:
- business workflows
- screen contracts
- logical element keys
- assertions
- test data

### Changeable layer
These parts may vary between legacy and renewed applications:
- automation ids
- displayed names
- tree navigation
- control types
- wait behavior
- UIA2 vs UIA3 choice

## How to use

### 1. Define a screen contract

```csharp
public interface ICustomerMaintenanceScreen
{
    void EnterCustomerCode(string value);
    void EnterCustomerName(string value);
    void SelectStatus(string value);
    void Save();
    string ReadStatusMessage();
}
```

### 2. Define logical keys

```csharp
public static class CustomerMaintenanceKeys
{
    public const string CustomerCode = "CustomerMaintenance.CustomerCode";
    public const string CustomerName = "CustomerMaintenance.CustomerName";
    public const string Status = "CustomerMaintenance.Status";
    public const string Save = "CustomerMaintenance.Save";
    public const string StatusMessage = "CustomerMaintenance.StatusMessage";
}
```

### 3. Create one field map per application

Legacy example:

```csharp
public sealed class LegacyCustomerMaintenanceFieldMap : DictionaryFieldMap
{
    public LegacyCustomerMaintenanceFieldMap()
    {
        Register(CustomerMaintenanceKeys.CustomerCode,
            SelectorDefinition.Create(SelectorCandidate.ByAutomationId("txtCustomerCode")));
    }
}
```

Renewed example:

```csharp
public sealed class RenewedCustomerMaintenanceFieldMap : DictionaryFieldMap
{
    public RenewedCustomerMaintenanceFieldMap()
    {
        Register(CustomerMaintenanceKeys.CustomerCode,
            SelectorDefinition.Create(SelectorCandidate.ByAutomationId("CustomerCodeTextBox")));
    }
}
```

### 4. Create one screen adapter per application

Both adapters implement the same contract but can resolve elements differently.

### 5. Register applications

```csharp
var registry = new ApplicationRegistry();

registry.Register(new ApplicationProfile(
    applicationKey: "Legacy",
    executablePath: @"C:\Apps\LegacyApp.exe",
    mainWindowTitle: "Legacy Customer Management",
    automationEngine: AutomationEngine.UIA2));

registry.Register(new ApplicationProfile(
    applicationKey: "Renewed",
    executablePath: @"C:\Apps\RenewedApp.exe",
    mainWindowTitle: "Renewed Customer Management",
    automationEngine: AutomationEngine.UIA3));
```

### 6. Build the adapter at runtime

```csharp
var adapterFactory = new CustomerMaintenanceAdapterFactory();
var screen = adapterFactory.Create("Renewed", resolver, elementAdapterFactory, session.MainWindow);
```

### 7. Use workflows in tests

```csharp
var workflow = new CustomerMaintenanceWorkflow(screen);

workflow.CreateCustomer("C1001", "Contoso Ltd", "Active");
Assert.That(screen.ReadStatusMessage(), Is.EqualTo("Saved successfully"));
```

## Extension points

- Add a new application by creating a new field map and adapter.
- Add a new screen by creating a new contract, keys, field maps, and screen implementations.
- Add selector strategies by extending `SelectorKind` and `FlaUiElementResolver`.
- Add framework services for grids, dialogs, screenshots, logging, and reporting.

## Recommended conventions

- Keep **tests free of locator logic**
- Never use `FindFirstDescendant(...)` directly inside tests
- Put selector differences inside field maps and adapters
- Prefer workflows for business scenarios
- Keep one **logical key** per business element
- Use fallback selectors where helpful
- Keep retry behavior centralized

## Packages used

This solution is prepared for:
- `FlaUI.Core`
- `FlaUI.UIA2`
- `FlaUI.UIA3`
- `NUnit`
- `NUnit3TestAdapter`
- `Microsoft.NET.Test.Sdk`
- `Moq`

Because current FlaUI releases support **.NET Framework 4.8**, targeting **net48** is the cleanest choice for a reusable desktop automation framework.

## Build

Open the solution in Visual Studio and restore NuGet packages.

Or from command line:

```powershell
nuget restore UiAutomationFramework.sln
msbuild UiAutomationFramework.sln /t:Build /p:Configuration=Release
```

## Suggested next steps

1. Replace the sample `CustomerMaintenance` contract with your real business module contracts.
2. Add logical keys for every screen element you care about.
3. Implement the legacy adapter using your VB app selectors.
4. Implement the renewed adapter using your C# app selectors.
5. Reuse the same tests and workflows across both targets.

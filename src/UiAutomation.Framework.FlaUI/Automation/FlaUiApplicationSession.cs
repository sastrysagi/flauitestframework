// ***********************************************************************
// Assembly         : UiAutomation.Framework.FlaUI
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="FlaUiApplicationSession.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA2;
using FlaUI.UIA3;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.FlaUI.Automation
{
    /// <summary>
    /// FlaUI-based implementation of an application session.
    /// Responsible for launching or attaching to the target application,
    /// initializing the selected automation engine, exposing the main window,
    /// and managing application lifetime during UI automation.
    /// </summary>
    /// <seealso cref="IApplicationSession" />
    public sealed class FlaUiApplicationSession : IApplicationSession
    {
        /// <summary>
        /// The profile
        /// </summary>
        private readonly ApplicationProfile _profile;
        /// <summary>
        /// The application
        /// </summary>
        private Application _application;
        /// <summary>
        /// The automation
        /// </summary>
        private AutomationBase _automation;

        public FlaUiApplicationSession(ApplicationProfile profile)
        {
            _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        }

        /// <summary>
        /// Gets the application key.
        /// </summary>
        /// <value>The application key.</value>
        public string ApplicationKey => _profile.ApplicationKey;

        /// <summary>
        /// Gets the main window.
        /// </summary>
        /// <value>The main window.</value>
        public object MainWindow { get; private set; }

        public void Launch()
        {
            _application = Application.Launch(_profile.ExecutablePath);

            _automation = _profile.AutomationEngine == AutomationEngine.UIA2
                ? (AutomationBase)new UIA2Automation()
                : new UIA3Automation();

            Window mainWindow = null;
            var deadline = DateTime.UtcNow.AddSeconds(15);

            while (DateTime.UtcNow < deadline)
            {
                mainWindow = _application.GetMainWindow(_automation);
                if (mainWindow != null)
                {
                    break;
                }
            }

            if (mainWindow == null)
            {
                throw new InvalidOperationException($"Unable to locate the main window for '{_profile.ApplicationKey}'.");
            }

            MainWindow = mainWindow;
        }

        /// <summary>
        /// Closes this instance.
        /// </summary>
        public void Close()
        {
            try
            {
                _application?.Close();
            }
            finally
            {
                _automation?.Dispose();
                _application?.Dispose();
            }
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Close();
        }
    }
}

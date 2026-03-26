// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="ApplicationProfile.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Defines the configuration of an application under test, including executable path,
    /// window identification, startup settings, and the automation engine to use.
    /// This model allows the framework to launch and manage different target applications
    /// through a common structure.
    /// </summary>
    public sealed class ApplicationProfile
    {
        public ApplicationProfile(string applicationKey, string executablePath, string mainWindowTitle, AutomationEngine automationEngine)
        {
            if (string.IsNullOrWhiteSpace(applicationKey))
            {
                throw new ArgumentException("Application key is required.", nameof(applicationKey));
            }

            ApplicationKey = applicationKey;
            ExecutablePath = executablePath;
            MainWindowTitle = mainWindowTitle;
            AutomationEngine = automationEngine;
        }

        /// <summary>
        /// Gets the application key.
        /// </summary>
        /// <value>The application key.</value>
        public string ApplicationKey { get; }

        /// <summary>
        /// Gets the executable path.
        /// </summary>
        /// <value>The executable path.</value>
        public string ExecutablePath { get; }

        /// <summary>
        /// Gets the main window title.
        /// </summary>
        /// <value>The main window title.</value>
        public string MainWindowTitle { get; }

        /// <summary>
        /// Gets the automation engine.
        /// </summary>
        /// <value>The automation engine.</value>
        public AutomationEngine AutomationEngine { get; }
    }
}

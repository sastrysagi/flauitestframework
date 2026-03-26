// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IApplicationSession.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

using System;

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Represents a live automation session for a running application.
    /// Exposes lifecycle operations such as start, attach, access to the main window,
    /// and cleanup after execution.
    /// </summary>
    public interface IApplicationSession : IDisposable
    {
        /// <summary>
        /// Gets the application key.
        /// </summary>
        /// <value>The application key.</value>
        string ApplicationKey { get; }

        /// <summary>
        /// Gets the main window.
        /// </summary>
        /// <value>The main window.</value>
        object MainWindow { get; }

        /// <summary>
        /// Launches this instance.
        /// </summary>
        void Launch();

        /// <summary>
        /// Closes this instance.
        /// </summary>
        void Close();
    }
}

// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="AutomationEngine.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Specifies which FlaUI automation backend should be used to drive the application.
    /// Common options are UIA2 and UIA3, chosen based on the technology and stability
    /// of the target application.
    /// </summary>
    public enum AutomationEngine
    {
        /// <summary>
        /// The UI a2
        /// </summary>
        UIA2 = 1,
        /// <summary>
        /// The UI a3
        /// </summary>
        UIA3 = 2
    }
}

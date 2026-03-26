// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="SelectorKind.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Identifies the type of selector being used to locate a UI element,
    /// such as AutomationId, Name, ClassName, or ControlType.
    /// Guides the resolver in choosing the correct lookup strategy.
    /// </summary>
    public enum SelectorKind
    {
        /// <summary>
        /// The automation identifier
        /// </summary>
        AutomationId = 1,
        /// <summary>
        /// The name
        /// </summary>
        Name = 2,
        /// <summary>
        /// The class name
        /// </summary>
        ClassName = 3,
        /// <summary>
        /// The control type
        /// </summary>
        ControlType = 4,
        /// <summary>
        /// The x path
        /// </summary>
        XPath = 5,
        /// <summary>
        /// The custom
        /// </summary>
        Custom = 6
    }
}

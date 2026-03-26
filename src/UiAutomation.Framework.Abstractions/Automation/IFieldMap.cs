// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IFieldMap.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Maps framework-level logical field names to concrete selector definitions
    /// for a specific application or screen.
    /// This abstraction allows the same test logic to work across applications
    /// with different UI locator implementations.
    /// </summary>
    public interface IFieldMap
    {
        /// <summary>
        /// Gets the specified element key.
        /// </summary>
        /// <param name="elementKey">The element key.</param>
        /// <returns>SelectorDefinition.</returns>
        SelectorDefinition Get(string elementKey);
    }
}

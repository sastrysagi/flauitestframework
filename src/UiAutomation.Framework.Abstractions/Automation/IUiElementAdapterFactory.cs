// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IUiElementAdapterFactory.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Creates UI element adapters for resolved automation elements.
    /// Centralizes the logic for wrapping raw UI elements in framework-friendly
    /// control abstractions.
    /// </summary>
    public interface IUiElementAdapterFactory
    {
        /// <summary>
        /// Creates the specified raw element.
        /// </summary>
        /// <param name="rawElement">The raw element.</param>
        /// <returns>IUiElementAdapter.</returns>
        IUiElementAdapter Create(object rawElement);
    }
}

// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IElementResolver.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Resolves a logical field or control name into a real UI element within the application.
    /// Uses the configured field map and selector definitions to locate controls
    /// without exposing selector details to tests or workflows.
    /// </summary>
    public interface IElementResolver
    {
        /// <summary>
        /// Resolves the specified root.
        /// </summary>
        /// <param name="root">The root.</param>
        /// <param name="elementKey">The element key.</param>
        /// <returns>System.Object.</returns>
        object Resolve(object root, string elementKey);
    }
}

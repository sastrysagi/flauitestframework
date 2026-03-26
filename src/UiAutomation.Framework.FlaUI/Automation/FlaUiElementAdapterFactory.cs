// ***********************************************************************
// Assembly         : UiAutomation.Framework.FlaUI
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="FlaUiElementAdapterFactory.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using FlaUI.Core.AutomationElements;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.FlaUI.Automation
{
    /// <summary>
    /// Creates framework-friendly UI element adapters from raw FlaUI automation elements.
    /// Centralizes adapter creation so higher-level components can work with a common
    /// control abstraction instead of direct FlaUI element handling.
    /// </summary>
    /// <seealso cref="IUiElementAdapterFactory" />
    public sealed class FlaUiElementAdapterFactory : IUiElementAdapterFactory
    {
        public IUiElementAdapter Create(object rawElement)
        {
            if (!(rawElement is AutomationElement element))
            {
                throw new ArgumentException("Expected a FlaUI AutomationElement.", nameof(rawElement));
            }

            return new FlaUiElementAdapter(element);
        }
    }
}

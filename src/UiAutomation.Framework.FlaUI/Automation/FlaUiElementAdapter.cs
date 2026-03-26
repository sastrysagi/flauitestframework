// ***********************************************************************
// Assembly         : UiAutomation.Framework.FlaUI
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="FlaUiElementAdapter.cs" company="Thomson Reuters">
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
    /// Standard FlaUI-based wrapper around a resolved automation element.
    /// Provides a consistent way to interact with UI controls such as buttons,
    /// text boxes, combo boxes, and check boxes through the framework.
    /// </summary>
    /// <seealso cref="IUiElementAdapter" />
    public sealed class FlaUiElementAdapter : IUiElementAdapter
    {
        /// <summary>
        /// The element
        /// </summary>
        private readonly AutomationElement _element;

        public FlaUiElementAdapter(AutomationElement element)
        {
            _element = element ?? throw new ArgumentNullException(nameof(element));
        }

        /// <summary>
        /// Gets the raw element.
        /// </summary>
        /// <value>The raw element.</value>
        public object RawElement => _element;

        /// <summary>
        /// Enters the text.
        /// </summary>
        /// <param name="value">The value.</param>
        public void EnterText(string value)
        {
            var textBox = _element.AsTextBox();
            textBox.Text = value;
        }

        /// <summary>
        /// Clicks this instance.
        /// </summary>
        public void Click()
        {
            var invokePattern = _element.Patterns.Invoke.PatternOrDefault;
            if (invokePattern != null)
            {
                invokePattern.Invoke();
                return;
            }

            _element.Click();
        }

        /// <summary>
        /// Selects the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        public void Select(string value)
        {
            var comboBox = _element.AsComboBox();
            comboBox.Select(value);
        }

        /// <summary>
        /// Reads the text.
        /// </summary>
        /// <returns>System.String.</returns>
        public string ReadText()
        {
            return _element.Name;
        }
    }
}

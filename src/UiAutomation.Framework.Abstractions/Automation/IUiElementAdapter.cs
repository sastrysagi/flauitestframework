// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IUiElementAdapter.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Defines a standard wrapper around a UI control.
    /// Provides a consistent interaction surface for actions such as click, text entry,
    /// selection, and value retrieval, independent of the underlying UI technology.
    /// </summary>
    public interface IUiElementAdapter
    {
        /// <summary>
        /// Gets the raw element.
        /// </summary>
        /// <value>The raw element.</value>
        object RawElement { get; }

        /// <summary>
        /// Enters the text.
        /// </summary>
        /// <param name="value">The value.</param>
        void EnterText(string value);

        /// <summary>
        /// Clicks this instance.
        /// </summary>
        void Click();

        /// <summary>
        /// Selects the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        void Select(string value);

        /// <summary>
        /// Reads the text.
        /// </summary>
        /// <returns>System.String.</returns>
        string ReadText();
    }
}

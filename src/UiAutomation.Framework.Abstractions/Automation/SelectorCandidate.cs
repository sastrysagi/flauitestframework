// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="SelectorCandidate.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

using System;

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Represents a single possible selector used to locate a UI element.
    /// A field can have multiple candidates to support fallback strategies
    /// across different applications or UI variations.
    /// </summary>
    public sealed class SelectorCandidate
    {
        public SelectorCandidate(SelectorKind kind, string value, string description = null)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Selector value cannot be null or whitespace.", nameof(value));
            }

            Kind = kind;
            Value = value;
            Description = description ?? value;
        }

        /// <summary>
        /// Gets the kind.
        /// </summary>
        /// <value>The kind.</value>
        public SelectorKind Kind { get; }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>The value.</value>
        public string Value { get; }

        /// <summary>
        /// Gets the description.
        /// </summary>
        /// <value>The description.</value>
        public string Description { get; }

        /// <summary>
        /// Bies the automation identifier.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="description">The description.</param>
        /// <returns>SelectorCandidate.</returns>
        public static SelectorCandidate ByAutomationId(string value, string description = null)
            => new SelectorCandidate(SelectorKind.AutomationId, value, description);

        /// <summary>
        /// Bies the name.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="description">The description.</param>
        /// <returns>SelectorCandidate.</returns>
        public static SelectorCandidate ByName(string value, string description = null)
            => new SelectorCandidate(SelectorKind.Name, value, description);

        /// <summary>
        /// Bies the name of the class.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="description">The description.</param>
        /// <returns>SelectorCandidate.</returns>
        public static SelectorCandidate ByClassName(string value, string description = null)
            => new SelectorCandidate(SelectorKind.ClassName, value, description);

        /// <summary>
        /// Bies the type of the control.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="description">The description.</param>
        /// <returns>SelectorCandidate.</returns>
        public static SelectorCandidate ByControlType(string value, string description = null)
            => new SelectorCandidate(SelectorKind.ControlType, value, description);

        /// <summary>
        /// Bies the x path.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="description">The description.</param>
        /// <returns>SelectorCandidate.</returns>
        public static SelectorCandidate ByXPath(string value, string description = null)
            => new SelectorCandidate(SelectorKind.XPath, value, description);

        /// <summary>
        /// Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        /// <returns>A <see cref="System.String" /> that represents this instance.</returns>
        public override string ToString()
        {
            return $"{Kind}: {Value}";
        }
    }
}

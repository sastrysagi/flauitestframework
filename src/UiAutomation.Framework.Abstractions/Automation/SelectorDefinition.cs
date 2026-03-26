// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="SelectorDefinition.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Represents the full locator definition for a logical field.
    /// Contains one or more selector candidates that the resolver can evaluate
    /// to find the target UI element.
    /// </summary>
    public sealed class SelectorDefinition
    {
        public SelectorDefinition(IReadOnlyCollection<SelectorCandidate> candidates)
        {
            if (candidates == null || candidates.Count == 0)
            {
                throw new ArgumentException("At least one selector candidate is required.", nameof(candidates));
            }

            Candidates = candidates;
        }

        /// <summary>
        /// Gets the candidates.
        /// </summary>
        /// <value>The candidates.</value>
        public IReadOnlyCollection<SelectorCandidate> Candidates { get; }

        /// <summary>
        /// Creates the specified candidates.
        /// </summary>
        /// <param name="candidates">The candidates.</param>
        /// <returns>SelectorDefinition.</returns>
        public static SelectorDefinition Create(params SelectorCandidate[] candidates)
        {
            return new SelectorDefinition(candidates.ToList());
        }
    }
}

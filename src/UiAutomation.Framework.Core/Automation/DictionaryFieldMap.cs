// ***********************************************************************
// Assembly         : UiAutomation.Framework.Core
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="DictionaryFieldMap.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.Core.Automation
{
    /// <summary>
    /// Dictionary-based implementation of the field map.
    /// Stores logical field names and their selector definitions for a screen
    /// or application, enabling flexible locator mapping without hardcoding
    /// selectors in tests or workflows.
    /// </summary>
    /// <seealso cref="IFieldMap" />
    public abstract class DictionaryFieldMap : IFieldMap
    {
        /// <summary>
        /// The selectors
        /// </summary>
        private readonly Dictionary<string, SelectorDefinition> _selectors = new Dictionary<string, SelectorDefinition>(StringComparer.OrdinalIgnoreCase);

        protected void Register(string key, SelectorDefinition selectorDefinition)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException("Key is required.", nameof(key));
            }

            _selectors[key] = selectorDefinition;
        }

        public SelectorDefinition Get(string elementKey)
        {
            if (string.IsNullOrWhiteSpace(elementKey))
            {
                throw new ArgumentException("Element key is required.", nameof(elementKey));
            }

            if (!_selectors.TryGetValue(elementKey, out var selector))
            {
                throw new KeyNotFoundException($"Element key '{elementKey}' is not registered in the current field map.");
            }

            return selector;
        }
    }
}

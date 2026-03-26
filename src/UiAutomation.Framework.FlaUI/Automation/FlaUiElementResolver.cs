// ***********************************************************************
// Assembly         : UiAutomation.Framework.FlaUI
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="FlaUiElementResolver.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using fc = FlaUI.Core;
using FlaUI.Core.AutomationElements;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.FlaUI.Automation
{
    /// <summary>
    /// Resolves logical field names into real FlaUI automation elements.
    /// Uses field maps and selector definitions to locate controls within
    /// the application window while hiding locator details from tests and workflows.
    /// </summary>
    /// <seealso cref="IElementResolver" />
    public sealed class FlaUiElementResolver : IElementResolver
    {
        /// <summary>
        /// The field map
        /// </summary>
        private readonly IFieldMap _fieldMap;
        /// <summary>
        /// The wait policy
        /// </summary>
        private readonly IWaitPolicy _waitPolicy;

        public FlaUiElementResolver(IFieldMap fieldMap, IWaitPolicy waitPolicy)
        {
            _fieldMap = fieldMap ?? throw new ArgumentNullException(nameof(fieldMap));
            _waitPolicy = waitPolicy ?? throw new ArgumentNullException(nameof(waitPolicy));
        }

        public object Resolve(object root, string elementKey)
        {
            if (!(root is AutomationElement automationRoot))
            {
                throw new ArgumentException("Root must be a FlaUI AutomationElement.", nameof(root));
            }

            var selector = _fieldMap.Get(elementKey);

            return _waitPolicy.Execute(
                () => Find(automationRoot, selector),
                TimeSpan.FromSeconds(10),
                $"Resolve element '{elementKey}'");
        }

        private static AutomationElement Find(AutomationElement root, SelectorDefinition selectorDefinition)
        {
            foreach (var candidate in selectorDefinition.Candidates)
            {
                AutomationElement element = null;

                switch (candidate.Kind)
                {
                    case SelectorKind.AutomationId:
                        element = root.FindFirstDescendant(cf => cf.ByAutomationId(candidate.Value));
                        break;
                    case SelectorKind.Name:
                        element = root.FindFirstDescendant(cf => cf.ByName(candidate.Value));
                        break;
                    case SelectorKind.ClassName:
                        element = root.FindFirstDescendant(cf => cf.ByClassName(candidate.Value));
                        break;
                    case SelectorKind.ControlType:
                        element = root.FindFirstDescendant(cf => cf.ByControlType(ParseControlType(candidate.Value)));
                        break;
                    default:
                        throw new NotSupportedException($"Selector kind '{candidate.Kind}' is not implemented in FlaUiElementResolver.");
                }

                if (element != null)
                {
                    return element;
                }
            }

            return null;
        }

        private static fc.Definitions.ControlType ParseControlType(string value)
        {
           fc.Definitions.ControlType controlType;
            if (!Enum.TryParse<fc.Definitions.ControlType>(value, true, out controlType))
            {
                throw new InvalidOperationException($"'{value}' is not a valid FlaUI control type.");
            }

            return controlType;
        }
    }
}

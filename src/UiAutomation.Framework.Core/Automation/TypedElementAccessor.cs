// ***********************************************************************
// Assembly         : UiAutomation.Framework.Core
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="TypedElementAccessor.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.Core.Automation
{
    /// <summary>
    /// Provides helper methods for converting resolved UI elements into strongly-typed
    /// control abstractions such as buttons, text boxes, combo boxes, and check boxes.
    /// Centralizes safe access to typed controls used by higher-level screen objects.
    /// </summary>
    public sealed class TypedElementAccessor
    {
        /// <summary>
        /// The resolver
        /// </summary>
        private readonly IElementResolver _resolver;
        /// <summary>
        /// The adapter factory
        /// </summary>
        private readonly IUiElementAdapterFactory _adapterFactory;
        /// <summary>
        /// The root
        /// </summary>
        private readonly object _root;

        public TypedElementAccessor(IElementResolver resolver, IUiElementAdapterFactory adapterFactory, object root)
        {
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            _adapterFactory = adapterFactory ?? throw new ArgumentNullException(nameof(adapterFactory));
            _root = root ?? throw new ArgumentNullException(nameof(root));
        }

        /// <summary>
        /// Gets the specified element key.
        /// </summary>
        /// <param name="elementKey">The element key.</param>
        /// <returns>IUiElementAdapter.</returns>
        public IUiElementAdapter Get(string elementKey)
        {
            var rawElement = _resolver.Resolve(_root, elementKey);
            return _adapterFactory.Create(rawElement);
        }
    }
}

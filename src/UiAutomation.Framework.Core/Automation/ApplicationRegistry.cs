// ***********************************************************************
// Assembly         : UiAutomation.Framework.Core
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="ApplicationRegistry.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************
using System;
using System.Collections.Generic;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.Core.Automation
{
    /// <summary>
    /// Default implementation of the application registry.
    /// Stores and returns application profiles so the framework can resolve
    /// target application configuration by key or name at runtime.
    /// </summary>
    /// <seealso cref="IApplicationRegistry" />
    public sealed class ApplicationRegistry : IApplicationRegistry
    {
        /// <summary>
        /// The profiles
        /// </summary>
        private readonly Dictionary<string, ApplicationProfile> _profiles = new Dictionary<string, ApplicationProfile>(StringComparer.OrdinalIgnoreCase);

        public void Register(ApplicationProfile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            _profiles[profile.ApplicationKey] = profile;
        }

        public ApplicationProfile Get(string applicationKey)
        {
            if (string.IsNullOrWhiteSpace(applicationKey))
            {
                throw new ArgumentException("Application key is required.", nameof(applicationKey));
            }

            if (!_profiles.TryGetValue(applicationKey, out var profile))
            {
                throw new KeyNotFoundException($"Application profile '{applicationKey}' is not registered.");
            }

            return profile;
        }
    }
}

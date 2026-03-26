// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IApplicationRegistry.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Provides access to registered application profiles.
    /// Acts as a lookup store for retrieving application configuration details
    /// by key or name at runtime.
    /// </summary>
    public interface IApplicationRegistry
    {
        /// <summary>
        /// Registers the specified profile.
        /// </summary>
        /// <param name="profile">The profile.</param>
        void Register(ApplicationProfile profile);

        /// <summary>
        /// Gets the specified application key.
        /// </summary>
        /// <param name="applicationKey">The application key.</param>
        /// <returns>ApplicationProfile.</returns>
        ApplicationProfile Get(string applicationKey);
    }
}

// ***********************************************************************
// Assembly         : UiAutomation.Framework.FlaUI
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="FlaUiApplicationSessionFactory.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.FlaUI.Automation
{
    /// <summary>
    /// Creates FlaUI-backed application sessions for configured applications.
    /// Encapsulates the logic required to construct the correct session type
    /// based on the application profile and selected automation engine.
    /// </summary>
    /// <seealso cref="IApplicationSessionFactory" />
    public sealed class FlaUiApplicationSessionFactory : IApplicationSessionFactory
    {
        /// <summary>
        /// Creates the specified profile.
        /// </summary>
        /// <param name="profile">The profile.</param>
        /// <returns>IApplicationSession.</returns>
        public IApplicationSession Create(ApplicationProfile profile)
        {
            return new FlaUiApplicationSession(profile);
        }
    }
}

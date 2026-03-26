// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IApplicationSessionFactory.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// ***********************************************************************

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Creates application sessions for configured target applications.
    /// Encapsulates the logic required to launch or attach to an application
    /// and initialize the appropriate automation engine.
    /// </summary>
    public interface IApplicationSessionFactory
    {
        /// <summary>
        /// Creates the specified profile.
        /// </summary>
        /// <param name="profile">The profile.</param>
        /// <returns>IApplicationSession.</returns>
        IApplicationSession Create(ApplicationProfile profile);
    }
}

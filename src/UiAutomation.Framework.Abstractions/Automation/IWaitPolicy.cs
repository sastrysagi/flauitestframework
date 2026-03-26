// ***********************************************************************
// Assembly         : UiAutomation.Framework.Abstractions
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="IWaitPolicy.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;

namespace UiAutomation.Framework.Abstractions.Automation
{
    /// <summary>
    /// Defines the retry and wait behavior used during UI automation.
    /// Helps handle timing issues by repeatedly attempting operations until
    /// a condition is met or a timeout occurs.
    /// </summary>
    public interface IWaitPolicy
    {
        /// <summary>
        /// Executes the specified action.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="action">The action.</param>
        /// <param name="timeout">The timeout.</param>
        /// <param name="operationName">Name of the operation.</param>
        /// <returns>T.</returns>
        T Execute<T>(Func<T> action, TimeSpan timeout, string operationName) where T : class;
    }
}

// ***********************************************************************
// Assembly         : UiAutomation.Framework.Core
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="DefaultWaitPolicy.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Diagnostics;
using System.Threading;
using UiAutomation.Framework.Abstractions.Automation;

namespace UiAutomation.Framework.Core.Automation
{
    /// <summary>
    /// Default implementation of the wait policy used by the framework.
    /// Provides retry and timeout behavior for UI operations, helping automation
    /// handle delayed control availability and transient timing issues.
    /// </summary>
    /// <seealso cref="IWaitPolicy" />
    public sealed class DefaultWaitPolicy : IWaitPolicy
    {
        /// <summary>
        /// The poll interval
        /// </summary>
        private readonly TimeSpan _pollInterval;

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultWaitPolicy"/> class.
        /// </summary>
        public DefaultWaitPolicy()
            : this(TimeSpan.FromMilliseconds(250))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultWaitPolicy"/> class.
        /// </summary>
        /// <param name="pollInterval">The poll interval.</param>
        public DefaultWaitPolicy(TimeSpan pollInterval)
        {
            _pollInterval = pollInterval;
        }

        public T Execute<T>(Func<T> action, TimeSpan timeout, string operationName) where T : class
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            var stopwatch = Stopwatch.StartNew();
            Exception lastException = null;

            while (stopwatch.Elapsed < timeout)
            {
                try
                {
                    var result = action();
                    if (result != null)
                    {
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    lastException = ex;
                }

                Thread.Sleep(_pollInterval);
            }

            throw new TimeoutException($"Operation '{operationName}' timed out after {timeout}. Last error: {lastException?.Message}");
        }
    }
}

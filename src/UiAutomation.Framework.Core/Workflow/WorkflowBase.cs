// ***********************************************************************
// Assembly         : UiAutomation.Framework.Core
// Author           : Venkata Uma Maheswara Sastry Sagi
// Created          : 03-25-2026
// ***********************************************************************
// <copyright file="WorkflowBase.cs" company="Thomson Reuters">
//     Copyright (c) Thomson Reuters. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using UiAutomation.Framework.Abstractions.Workflow;

namespace UiAutomation.Framework.Core.Workflow
{
    /// <summary>
    /// Base class for reusable UI automation workflows.
    /// Provides common functionality and shared dependencies for business workflows
    /// that coordinate multiple screen interactions in an end-to-end scenario.
    /// </summary>
    public abstract class WorkflowBase : IWorkflow
    {
        protected static void EnsureNotNull(object value, string name)
        {
            if (value == null)
            {
                throw new ArgumentNullException(name);
            }
        }
    }
}

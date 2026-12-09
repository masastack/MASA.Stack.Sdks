// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.BuildingBlocks.StackSdks.Auth.Service;

public interface IDepartmentService
{
    /// <summary>
    /// Get the department tree.
    /// Returns the root departments only; every department carries its sub-departments recursively in
    /// <see cref="DepartmentModel.Children"/>, so callers do not need to assemble the hierarchy themselves.
    /// </summary>
    /// <returns>The root departments, or an empty list when there is none.</returns>
    Task<List<DepartmentModel>> GetListAsync();
}

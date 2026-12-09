// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.BuildingBlocks.StackSdks.Auth.Contracts.Model;

public class DepartmentModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Direct sub-departments, nested recursively. Empty for a leaf department.
    /// </summary>
    public List<DepartmentModel> Children { get; set; } = new();

    public bool IsRoot { get; set; }
}

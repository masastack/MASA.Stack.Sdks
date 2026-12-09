// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.Contrib.StackSdks.Auth.Service;

public class DepartmentService : IDepartmentService
{
    readonly ICaller _caller;

    public DepartmentService(ICaller caller)
    {
        _caller = caller;
    }

    public async Task<List<DepartmentModel>> GetListAsync()
    {
        var requestUri = "api/department/list";
        return await _caller.GetAsync<List<DepartmentModel>>(requestUri) ?? new();
    }
}

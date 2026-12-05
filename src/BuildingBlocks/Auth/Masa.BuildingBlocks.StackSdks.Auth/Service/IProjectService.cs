// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.BuildingBlocks.StackSdks.Auth.Service;

public interface IProjectService
{
    Task<List<ProjectModel>> GetGlobalNavigations(string clientId, Guid? userId = null);

    Task<List<ProjectModel>> GetNavigationsByAppId(params string[] appIds);

    Task<NavDetailModel?> GetMenuDetailAsync(Guid menuId);

    Task UpdateMenuAsync(UpdateNavModel input);

    /// <summary>
    /// 获取 UI 应用及菜单
    /// </summary>
    /// <param name="clientId">可选，指定后按全局导航可见性配置过滤对该 client 不可见的应用</param>
    Task<List<ProjectModel>> GetUIAndMenusAsync(string? clientId = null);
}

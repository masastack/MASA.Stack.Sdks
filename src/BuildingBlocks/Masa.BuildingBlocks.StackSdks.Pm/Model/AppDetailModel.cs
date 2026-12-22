// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.BuildingBlocks.StackSdks.Pm.Model;

public class AppDetailModel : ModelBase
{
    public int ProjectId { get; set; }

    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Identity { get; set; } = "";

    public string Description { get; set; } = "";

    public AppTypes Type { get; set; }

    public ServiceTypes ServiceType { get; set; }

    public string Url { get; set; } = "";

    public string SwaggerUrl { get; set; } = "";

    /// <summary>
    /// 源码仓库地址。应用未配置时，自动使用所属项目的仓库地址
    /// </summary>
    public string RepositoryUrl { get; set; } = "";

    /// <summary>
    /// 源码分支。应用未配置时，自动使用所属项目的分支（项目默认 main）
    /// </summary>
    public string Branch { get; set; } = "main";

    /// <summary>
    /// <see cref="RepositoryUrl"/> 是否来自项目（应用自身未配置）
    /// </summary>
    public bool RepositoryUrlInherited { get; set; }

    /// <summary>
    /// <see cref="Branch"/> 是否来自项目（应用自身未配置）
    /// </summary>
    public bool BranchInherited { get; set; }

    /// <summary>
    /// 源码仓库中的项目名称
    /// </summary>
    public string SourceProjectName { get; set; } = "";

    /// <summary>
    /// 源码中使用的环境
    /// </summary>
    public string SourceEnvironment { get; set; } = "";

    public List<EnvironmentClusterModel> EnvironmentClusters { get; set; } = new();

    public List<Guid> ResponsibilityUserIds { get; set; } = new();
}

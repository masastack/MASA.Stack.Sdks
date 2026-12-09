// Copyright (c) MASA Stack All rights reserved.
// Licensed under the MIT License. See LICENSE.txt in the project root for license information.

namespace Masa.Contrib.StackSdks.Auth;

public class AuthClient : IAuthClient
{
    public AuthClient(ICaller caller, IMultiEnvironmentUserContext userContext, IMultilevelCacheClient multilevelCacheClient)
    {
        UserService = new UserService(caller, userContext, multilevelCacheClient);
        SubjectService = new SubjectService(caller);
        DepartmentService = new DepartmentService(caller);
        TeamService = new TeamService(caller, userContext);
        ProjectService = new ProjectService(caller, userContext);
        PermissionService = new PermissionService(caller, userContext);
        CustomLoginService = new CustomLoginService(caller);
        ThirdPartyIdpService = new ThirdPartyIdpService(caller, multilevelCacheClient);
        RoleService = new RoleService(caller);
        ClientService = new ClientService(caller);
        DynamicRoleService = new DynamicRoleService(caller);
        UserClaimService = new UserClaimService(caller);
        OperationLogService = new OperationLogService(caller);
    }

    public IUserService UserService { get; }

    public ISubjectService SubjectService { get; }

    public IDepartmentService DepartmentService { get; }

    public ITeamService TeamService { get; }

    public IPermissionService PermissionService { get; }

    public IProjectService ProjectService { get; }

    public ICustomLoginService CustomLoginService { get; }

    public IThirdPartyIdpService ThirdPartyIdpService { get; }

    public IOssService OssService { get; } = default!;

    public IRoleService RoleService { get; }

    public IClientService ClientService { get; }

    public IDynamicRoleService DynamicRoleService { get; }

    public IUserClaimService UserClaimService { get; }

    public IOperationLogService OperationLogService { get; }
}


using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.Configuration;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Notifications;
using Abp.Organizations;
using Abp.Runtime.Session;
using Abp.UI;
using Abp.Zero.Configuration;
using Common.gAMSPro.Models;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Consts;
using Core.gAMSPro.CoreModule.Utils;
using GSOFTcore.gAMSPro.Authorization.Permissions;
using GSOFTcore.gAMSPro.Authorization.Permissions.Dto;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using GSOFTcore.gAMSPro.Authorization.Users.Exporting;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.Notifications;
using GSOFTcore.gAMSPro.Organizations.Dto;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using GSOFTcore.gAMSPro.Url;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization.Users
{
    [AbpAuthorize(AppPermissions.Pages_Administration_Users)]
    public class UserAppService : gAMSProAppServiceBase, IUserAppService
    {
        public IAppUrlService AppUrlService { get; set; }

        private readonly RoleManager _roleManager;
        private readonly IUserEmailer _userEmailer;
        private readonly IUserListExcelExporter _userListExcelExporter;
        private readonly INotificationSubscriptionManager _notificationSubscriptionManager;
        private readonly IAppNotifier _appNotifier;
        private readonly IRepository<RolePermissionSetting, long> _rolePermissionRepository;
        private readonly IRepository<UserPermissionSetting, long> _userPermissionRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IUserPolicy _userPolicy;
        private readonly IEnumerable<IPasswordValidator<User>> _passwordValidators;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRoleManagementConfig _roleManagementConfig;
        private readonly IStoreProcedureProvider _storeProcedureProvider;
        private readonly IRepository<CM_BRANCH, string> _branchRepository;
        private readonly IRepository<CM_DEPARTMENT, string> _departmentRepository;
        private readonly IRepository<CM_AUTH_STATUS, string> authStatusRepository;
        private readonly IRepository<User, long> userRepository;

        public UserAppService(
            RoleManager roleManager,
            IUserEmailer userEmailer,
            IUserListExcelExporter userListExcelExporter,
            INotificationSubscriptionManager notificationSubscriptionManager,
            IAppNotifier appNotifier,
            IRepository<RolePermissionSetting, long> rolePermissionRepository,
            IRepository<UserPermissionSetting, long> userPermissionRepository,
            IRepository<UserRole, long> userRoleRepository,
            IRepository<Role> roleRepository,
            IUserPolicy userPolicy,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            IPasswordHasher<User> passwordHasher,
            IRepository<OrganizationUnit, long> organizationUnitRepository,
            IRoleManagementConfig roleManagementConfig,
            IRepository<CM_BRANCH, string> branchRepository,
            IRepository<CM_DEPARTMENT, string> departmentRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository,
            IRepository<User, long> userRepository,
            IStoreProcedureProvider storeProcedureProvider)
        {
            _roleManager = roleManager;
            _userEmailer = userEmailer;
            _userListExcelExporter = userListExcelExporter;
            _notificationSubscriptionManager = notificationSubscriptionManager;
            _appNotifier = appNotifier;
            _rolePermissionRepository = rolePermissionRepository;
            _userPermissionRepository = userPermissionRepository;
            _userRoleRepository = userRoleRepository;
            _userPolicy = userPolicy;
            _passwordValidators = passwordValidators;
            _passwordHasher = passwordHasher;
            _organizationUnitRepository = organizationUnitRepository;
            _roleManagementConfig = roleManagementConfig;
            _roleRepository = roleRepository;
            _storeProcedureProvider = storeProcedureProvider;
            _branchRepository = branchRepository;
            _departmentRepository = departmentRepository;
            this.authStatusRepository = authStatusRepository;
            this.userRepository = userRepository;

            AppUrlService = NullAppUrlService.Instance;
        }

        [HttpPost]
        public async Task<PagedResultDto<UserListDto>> GetUsers([FromBody]GetUsersInput input)
        {
            var query = await GetUsersFilteredQuery(input);
            var branchQuery = _branchRepository.GetAll().Where(x => x.RECORD_STATUS == RecordStatusConsts.Active && x.AUTH_STATUS == ApproveStatusConsts.Approve);
            var departmentQuery = _departmentRepository.GetAll().Where(x => x.RECORD_STATUS == RecordStatusConsts.Active && x.AUTH_STATUS == ApproveStatusConsts.Approve);
            var authStatusQuery = authStatusRepository.GetAll();


            var resultQuery = from user in query
                              join branch in branchQuery
                              on user.SubbrId equals branch.Id into bra
                              from branch in bra.DefaultIfEmpty()

                              join department in departmentQuery
                              on user.DEP_ID equals department.Id into dep
                              from department in dep.DefaultIfEmpty()

                              join authStatus in authStatusQuery
                              on user.AuthStatus equals authStatus.Id into authStatusInto
                              from authStatusOut in authStatusInto.DefaultIfEmpty()

                              select new
                              {
                                  User = user,
                                  BranchName = branch.BRANCH_NAME,
                                  DepartmentName = department.DEP_NAME,
                                  authStatusOut.AUTH_STATUS_NAME
                              };

            resultQuery = resultQuery.WhereIf(
                    !input.Filter.IsNullOrWhiteSpace(),
                    u =>
                        u.User.Name.Contains(input.Filter) ||
                        u.User.Surname.Contains(input.Filter) ||
                        u.User.UserName.Contains(input.Filter) ||
                        u.User.EmailAddress.Contains(input.Filter) ||
                        u.BranchName.Contains(input.Filter) ||
                        u.DepartmentName.Contains(input.Filter));

            var userCount = await resultQuery.CountAsync();

            if (!input.Sorting.IsNullOrWhiteSpace())
            {
                resultQuery = resultQuery.OrderBy(input.Sorting);
            }

            if (input.MaxResultCount < 0)
            {
                input.MaxResultCount = userCount;
            }

            var resultList = await resultQuery
                .PageBy(input)
                .ToListAsync();

            var userListDtos = new List<UserListDto>();

            foreach (var item in resultList)
            {
                var userListDto = ObjectMapper.Map<UserListDto>(item.User);
                userListDto.SubbrName = item.BranchName;
                userListDto.DeptName = item.DepartmentName;
                userListDto.AuthStatusName = item.AUTH_STATUS_NAME;
                userListDto.IsActive = item.User.IsActive && item.User.LockoutEndDateUtc == null;
                userListDtos.Add(userListDto);
            }

            await FillRoleNames(userListDtos);

            return new PagedResultDto<UserListDto>(
                userCount,
                userListDtos
                );
        }

        [HttpPost]
        public async Task<FileDto> GetUsersToExcel([FromBody]GetUsersInput input)
        {
            input.MaxResultCount = -1;
            var users = (await GetUsers(input)).Items;

            var userListDtos = ObjectMapper.Map<List<UserListDto>>(users);
            await FillRoleNames(userListDtos);

            return _userListExcelExporter.ExportToFile(userListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Create, AppPermissions.Pages_Administration_Users_Edit)]
        public async Task<GetUserForEditOutput> GetUserForEdit(NullableIdDto<long> input)
        {
            //Getting all available roles
            var userRoleDtos = await _roleManager.Roles
                .OrderBy(r => r.DisplayName)
                .Select(r => new UserRoleDto
                {
                    RoleId = r.Id,
                    RoleName = r.Name,
                    RoleDisplayName = r.DisplayName
                })
                .ToArrayAsync();

            var allOrganizationUnits = await _organizationUnitRepository.GetAllListAsync();

            var output = new GetUserForEditOutput
            {
                Roles = userRoleDtos,
                AllOrganizationUnits = ObjectMapper.Map<List<OrganizationUnitDto>>(allOrganizationUnits),
                MemberedOrganizationUnits = new List<string>()
            };

            if (!input.Id.HasValue)
            {
                //Creating a new user
                output.User = new UserEditDto
                {
                    IsActive = true,
                    ShouldChangePasswordOnNextLogin = true,
                    IsTwoFactorEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEnabled),
                    IsLockoutEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.UserLockOut.IsEnabled)
                };

                foreach (var defaultRole in await _roleManager.Roles.Where(r => r.IsDefault).ToListAsync())
                {
                    var defaultUserRole = userRoleDtos.FirstOrDefault(ur => ur.RoleName == defaultRole.Name);
                    if (defaultUserRole != null)
                    {
                        defaultUserRole.IsAssigned = true;
                    }
                }
            }
            else
            {
                //Editing an existing user
                var user = await UserManager.GetUserByIdAsync(input.Id.Value);

                output.User = ObjectMapper.Map<UserEditDto>(user);
                output.ProfilePictureId = user.ProfilePictureId;

                foreach (var userRoleDto in userRoleDtos)
                {
                    userRoleDto.IsAssigned = await UserManager.IsInRoleAsync(user, userRoleDto.RoleName);
                }

                var organizationUnits = await UserManager.GetOrganizationUnitsAsync(user);
                output.MemberedOrganizationUnits = organizationUnits.Select(ou => ou.Code).ToList();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_ChangePermissions)]
        public async Task<GetUserPermissionsForEditOutput> GetUserPermissionsForEdit(EntityDto<long> input)
        {
            var user = await UserManager.GetUserByIdAsync(input.Id);
            var permissions = PermissionManager.GetAllPermissions();
            var grantedPermissions = await UserManager.GetGrantedPermissionsAsync(user);

            return new GetUserPermissionsForEditOutput
            {
                Permissions = ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList(),
                GrantedPermissionNames = grantedPermissions.Select(p => p.Name).ToList()
            };
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_ChangePermissions)]
        public async Task ResetUserSpecificPermissions(EntityDto<long> input)
        {
            var user = await UserManager.GetUserByIdAsync(input.Id);
            await UserManager.ResetAllPermissionsAsync(user);
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_ChangePermissions)]
        public async Task UpdateUserPermissions(UpdateUserPermissionsInput input)
        {
            var user = await UserManager.GetUserByIdAsync(input.Id);
            var grantedPermissions = PermissionManager.GetPermissionsFromNamesByValidating(input.GrantedPermissionNames);
            await UserManager.SetGrantedPermissionsAsync(user, grantedPermissions);
        }
        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Edit)]
        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Create)]
        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Create)]
        [AbpAuthorize(AppPermissions.Pages_Administration_Users_ChangePermissions)]
        public async Task CreateOrUpdateUser(CreateOrUpdateUserInput input)
        {
            if (input.User.Id.HasValue)
            {
                await UpdateUserAsync(input);
            }
            else
            {
                await CreateUserAsync(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Delete)]
        public async Task DeleteUser(EntityDto<long> input)
        {
            if (input.Id == AbpSession.GetUserId())
            {
                throw new UserFriendlyException(L("YouCanNotDeleteOwnAccount"));
            }

            var user = await UserManager.GetUserByIdAsync(input.Id);
            CheckErrors(await UserManager.DeleteAsync(user));
        }

        public async Task ApproveUser(long id)
        {
            var user = await UserManager.GetUserByIdAsync(id);
            user.AuthStatus = ApproveStatusConsts.Approve;

            CheckErrors(await UserManager.UpdateAsync(user));
        }

        public async Task UnlockUser(EntityDto<long> input)
        {
            var user = await UserManager.GetUserByIdAsync(input.Id);
            user.Unlock();
        }
        
        public async Task LockUser(EntityDto<long> input)
        {
            var user = await UserManager.GetUserByIdAsync(input.Id);
            user.Lock();
        }

        protected virtual async Task<bool> IsApproveFunct(string pageName)
        {
            var item = (await _storeProcedureProvider.GetDataFromStoredProcedure<TL_MENU_IsApproveFunct_Result>(CoreStoreProcedureConsts.TL_MENU_ISAPPROVEFUNCT, new
            {
                MENU_NAME_EL = pageName
            })).FirstOrDefault();

            if (item == null)
            {
                return false;
            }

            return item.ISAPPROVE_FUNC == IsApproveFunctConsts.IsApprove;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Edit)]
        protected virtual async Task UpdateUserAsync(CreateOrUpdateUserInput input)
        {

            var user = await UserManager.FindByNameAsync(input.User.UserName);

            if (user != null && user.Id != input.User.Id)
            {
                throw new UserFriendlyException(message: L("UsernameAlreadyExists"));
            }

            //if (user != null && user.Id != input.User.Id)
            //{
            //    throw new UserFriendlyException(message: L("EmailExisted"));
            //}


            Debug.Assert(input.User.Id != null, "input.User.Id should be set.");
            user = await UserManager.FindByIdAsync(input.User.Id.Value.ToString());

            var isApproveFunct = await IsApproveFunct("Users");
            user.AuthStatus = isApproveFunct ? ApproveStatusConsts.NotApprove : ApproveStatusConsts.Approve;
            user.Email = input.User.EmailAddress;

            //Update user properties
            ObjectMapper.Map(input.User, user); //Passwords is not mapped (see mapping configuration)

            var branch = _branchRepository.GetAll().Where(x => x.Id == user.SubbrId).FirstOrDefault();

            if (branch != null)
            {
                user.BranchName = branch.BRANCH_NAME;
                user.BranchType = branch.BRANCH_TYPE;
            }


            if (input.SetRandomPassword)
            {
                var randomPassword = User.CreateRandomPassword();
                user.Password = _passwordHasher.HashPassword(user, randomPassword);
                input.User.Password = randomPassword;
            }
            else if (!input.User.Password.IsNullOrEmpty())
            {
                await UserManager.InitializeOptionsAsync(AbpSession.TenantId);
                CheckErrors(await UserManager.ChangePasswordAsync(user, input.User.Password));
            }


            var email = user.EmailAddress;

            user.EmailAddress = Guid.NewGuid().ToString() + "@test.com";

            CheckErrors(await UserManager.UpdateAsync(user));

            user.EmailAddress = email;
            user.NormalizedEmailAddress = email.ToUpper();

            await userRepository.UpdateAsync(user);




            //Update roles
            var roles = await UserManager.SetRolesAsync(user, input.AssignedRoleNames);
            if (roles != null)
            {
                CheckErrors(roles);
            }

            //update organization units
            //await UserManager.SetOrganizationUnitsAsync(user, input.OrganizationUnits.ToArray());

            if (input.SendActivationEmail)
            {
                user.SetNewEmailConfirmationCode();
                await _userEmailer.SendEmailActivationLinkAsync(
                    user,
                    AppUrlService.CreateEmailActivationUrlFormat(AbpSession.TenantId),
                    input.User.Password
                );
            }
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Users_Create)]
        protected virtual async Task CreateUserAsync(CreateOrUpdateUserInput input)
        {
            if (AbpSession.TenantId.HasValue)
            {
                await _userPolicy.CheckMaxUserCountAsync(AbpSession.GetTenantId());
            }

            var user = await UserManager.FindByNameAsync(input.User.UserName);

            if (user != null)
            {
                throw new UserFriendlyException(message: L("UsernameAlreadyExists"));
            }

            user = ObjectMapper.Map<User>(input.User); //Passwords is not mapped (see mapping configuration)

            var isApproveFunct = await IsApproveFunct("Users");
            user.AuthStatus = isApproveFunct ? ApproveStatusConsts.NotApprove : ApproveStatusConsts.Approve;

            user.TenantId = AbpSession.TenantId;
            user.Email = input.User.EmailAddress;
            user.UserCurrentLanguage = "vi";
            
            var currentUser = GetCurrentUser();

            var branch = _branchRepository.GetAll().Where(x => x.Id == user.SubbrId).FirstOrDefault();

            if (branch != null)
            {
                user.BranchName = branch.BRANCH_NAME;
                user.BranchType = branch.BRANCH_TYPE;
            }

            user.CreationTime = DateTime.Now;

            //Set password
            if (input.SetRandomPassword || input.User.Password.IsNullOrWhiteSpace())
            {
                var randomPassword = User.CreateRandomPassword();
                user.Password = _passwordHasher.HashPassword(user, randomPassword);
                input.User.Password = randomPassword;
            }
            else if (!input.User.Password.IsNullOrEmpty())
            {
                await UserManager.InitializeOptionsAsync(AbpSession.TenantId);
                foreach (var validator in _passwordValidators)
                {
                    CheckErrors(await validator.ValidateAsync(UserManager, user, input.User.Password));
                }

                user.Password = _passwordHasher.HashPassword(user, input.User.Password);
            }

            user.ShouldChangePasswordOnNextLogin = input.User.ShouldChangePasswordOnNextLogin;

            //Assign roles
            user.Roles = new Collection<UserRole>();
            foreach (var roleName in input.AssignedRoleNames)
            {
                var role = await _roleManager.GetRoleByNameAsync(roleName);
                user.Roles.Add(new UserRole(AbpSession.TenantId, user.Id, role.Id));
            }

            var email = user.EmailAddress;

            user.EmailAddress = Guid.NewGuid().ToString() + "@test.com";

            CheckErrors(await UserManager.CreateAsync(user));

            await CurrentUnitOfWork.SaveChangesAsync(); //To get new user's Id.
                                                        //Notifications

            user.EmailAddress = email;
            user.NormalizedEmailAddress = email.ToUpper();

            await userRepository.UpdateAsync(user);

            //            await _notificationSubscriptionManager.SubscribeToAllAvailableNotificationsAsync(user.ToUserIdentifier());
            await _appNotifier.WelcomeToTheApplicationAsync(user);

            //Organization Units
            await UserManager.SetOrganizationUnitsAsync(user, input.OrganizationUnits.ToArray());

            //Send activation email
            if (input.SendActivationEmail)
            {
                user.SetNewEmailConfirmationCode();
                await _userEmailer.SendEmailActivationLinkAsync(
                    user,
                    AppUrlService.CreateEmailActivationUrlFormat(AbpSession.TenantId),
                    input.User.Password
                );
            }
        }

        private async Task FillRoleNames(IReadOnlyCollection<UserListDto> userListDtos)
        {
            /* This method is optimized to fill role names to given list. */
            try
            {
                var userRoles = await _userRoleRepository.GetAll().ToListAsync();
                // Where(userRole => userListDtos.Any(user => user.Id == userRole.UserId) && userRole.TenantId == 1).ToListAsync();
                userRoles = (from ur in userRoles
                             join u in userListDtos on ur.UserId equals u.Id
                             where ur.TenantId == 1
                             select ur).ToList();
                var distinctRoleIds = userRoles.Select(userRole => userRole.RoleId).Distinct();

                foreach (var user in userListDtos)
                {
                    var rolesOfUser = userRoles.Where(userRole => userRole.UserId == user.Id).ToList();
                    user.Roles = ObjectMapper.Map<List<UserListRoleDto>>(rolesOfUser);
                }

                var roleNames = new Dictionary<int, string>();
                foreach (var roleId in distinctRoleIds)
                {
                    var role = await _roleManager.FindByIdAsync(roleId.ToString());
                    if (role != null && role.TenantId == 1)
                    {
                        roleNames[roleId] = role.DisplayName;
                    }
                }

                foreach (var userListDto in userListDtos)
                {
                    foreach (var userListRoleDto in userListDto.Roles)
                    {
                        if (roleNames.ContainsKey(userListRoleDto.RoleId))
                        {
                            userListRoleDto.RoleName = roleNames[userListRoleDto.RoleId];
                        }
                    }

                    userListDto.Roles = userListDto.Roles.Where(r => r.RoleName != null).OrderBy(r => r.RoleName).ToList();
                }
            }
            catch(Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }


        private async Task<IQueryable<User>> GetUsersFilteredQuery(IGetUsersInput input)
        {
            var userQuery = UserManager.Users.IgnoreQueryFilters();

            var currentUser = GetCurrentUser();

            List<string> branchs = null;

            if (input.SubbrId.IsNullOrWhiteSpace())
            {
                input.SubbrId = currentUser.SubbrId;
            }

            if (input.IndependentUnit)
            {
                branchs = new List<string>()
                {
                    input.SubbrId
                };
            }
            else
            {
                branchs = (await _storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_GETCHILDIDModel>(CoreStoreProcedureConsts.CM_BRANCH_GETCHILDID, new { BRANCH_ID = input.SubbrId }))
                .Select(x => x.BRANCH_ID)
                .ToList();
            }

            var query = UserManager.Users
                .WhereIf(input.Role.HasValue, u => u.Roles.Any(r => r.RoleId == input.Role.Value))
                .WhereIf(!input.UserName.IsNullOrWhiteSpace(), u => u.UserName.Trim().ToLower().Contains(input.UserName.Trim().ToLower()))
                .WhereIf(!input.AUTH_STATUS.IsNullOrWhiteSpace(), u => u.AuthStatus.Trim().ToLower().Contains(input.AUTH_STATUS.Trim().ToLower()))
                .WhereIf(input.OnlyLockedUsers, u => u.LockoutEndDateUtc.HasValue && u.LockoutEndDateUtc.Value > DateTime.UtcNow)
                .WhereIf(!input.DepId.IsNullOrWhiteSpace(), u => u.DEP_ID.Trim().ToLower().Contains(input.DepId.Trim().ToLower()))
                .WhereIf(branchs != null, u => branchs.Contains(u.SubbrId));

            if (!input.Permission.IsNullOrWhiteSpace())
            {
                var staticRoleNames = _roleManagementConfig.StaticRoles.Where(
                        r => r.GrantAllPermissionsByDefault &&
                             r.Side == AbpSession.MultiTenancySide
                    ).Select(r => r.RoleName).ToList();

                query = from user in query
                        join ur in _userRoleRepository.GetAll() on user.Id equals ur.UserId into urJoined
                        from ur in urJoined.DefaultIfEmpty()
                        join urr in _roleRepository.GetAll() on ur.RoleId equals urr.Id into urrJoined
                        from urr in urrJoined.DefaultIfEmpty()
                        join up in _userPermissionRepository.GetAll() on new { UserId = user.Id, Name = input.Permission } equals new { up.UserId, up.Name } into upJoined
                        from up in upJoined.DefaultIfEmpty()
                        join rp in _rolePermissionRepository.GetAll() on new { RoleId = ur == null ? 0 : ur.RoleId, Name = input.Permission } equals new { rp.RoleId, rp.Name } into rpJoined
                        from rp in rpJoined.DefaultIfEmpty()
                        where (up != null && up.IsGranted) ||
                              (up == null && rp != null && rp.IsGranted) ||
                              (up == null && rp == null && staticRoleNames.Contains(urr.Name))
                        group user by user
                    into userGrouped
                        select userGrouped.Key;
            }

            return query;
        }
        public Task CreateListUser(List<CreateOrUpdateUserInput> input)
        {
            throw new NotImplementedException();
        }
    }
}

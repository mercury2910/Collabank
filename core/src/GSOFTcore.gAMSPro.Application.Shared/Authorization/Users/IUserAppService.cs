using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization.Users
{
    public interface IUserAppService : IApplicationService
    {
        Task<PagedResultDto<UserListDto>> GetUsers(GetUsersInput input);

        Task<FileDto> GetUsersToExcel(GetUsersInput input);
        /// <summary>
        /// user chinh sua
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<GetUserForEditOutput> GetUserForEdit(NullableIdDto<long> input);

        Task<GetUserPermissionsForEditOutput> GetUserPermissionsForEdit(EntityDto<long> input);

        Task ResetUserSpecificPermissions(EntityDto<long> input);

        Task UpdateUserPermissions(UpdateUserPermissionsInput input);

        Task CreateOrUpdateUser(CreateOrUpdateUserInput input);

        Task CreateListUser(List<CreateOrUpdateUserInput> input);

        Task DeleteUser(EntityDto<long> input);

        Task ApproveUser(long id);

        Task UnlockUser(EntityDto<long> input);
        Task LockUser(EntityDto<long> input);
    }
}
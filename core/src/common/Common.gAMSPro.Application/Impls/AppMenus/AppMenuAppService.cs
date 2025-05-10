using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Localization;
using Common.gAMSPro.AppMenus.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.AsposeSample;
using Common.gAMSPro.Models;
using Core.gAMSPro;
using Core.gAMSPro.Consts;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Authorization.Permissions;
using GSOFTcore.gAMSPro.Caching;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Core.Authorization.Permissions;
using GSOFTcore.gAMSPro.Helper;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Reflection;
using System.Threading.Tasks;

namespace Common.gAMSPro.AppMenus
{
	[AbpAuthorize]
	public class AppMenuAppService : gAMSProCoreAppServiceBase, IAppMenuAppService
	{
		private IRepository<TL_MENU> appMenuRepository;
		private readonly IRepository<CM_ALLCODE> allCodeRepository;
		private readonly IRepository<CM_AUTH_STATUS, string> authStatusRepository;
		private IPermissionAppHelper permissionAppHelper;
		private readonly IAsposeAppService asposeAppService;
		private ICachingAppService cachingAppService;
		private readonly IMemoryCache memoryCache;
		private IDetailLoggerHelper detailLoggerHelper;


		private readonly gAMSProCommonApplicationModule gAMSProCommonApplicationModule;

		public AppMenuAppService(IRepository<TL_MENU> appMenuRepository,
			IRepository<CM_ALLCODE> allCodeRepository,
			gAMSProCommonApplicationModule gAMSProCommonApplicationModule,
			IPermissionAppHelper permissionAppHelper,
			IAsposeAppService asposeAppService,
			ICachingAppService cachingAppService,
			IMemoryCache memoryCache,
			IDetailLoggerHelper detailLoggerHelper,
			IRepository<CM_AUTH_STATUS, string> authStatusRepository)
		{
			this.appMenuRepository = appMenuRepository;
			this.allCodeRepository = allCodeRepository;
			this.authStatusRepository = authStatusRepository;
			this.gAMSProCommonApplicationModule = gAMSProCommonApplicationModule;
			this.permissionAppHelper = permissionAppHelper;
			this.asposeAppService = asposeAppService;
			this.cachingAppService = cachingAppService;
			this.memoryCache = memoryCache;
			this.detailLoggerHelper = detailLoggerHelper;

		}

		#region Public Method

		public List<AppMenuDto> GetAllMenus()
		{
			var key = detailLoggerHelper.StartLog("api/AppMenu/GetAllMenus");

			var permissions = PermissionManager.GetAllPermissions().Select(x => x.Name).ToList();
			List<AppMenuDto> appMenus = appMenuRepository
				   .GetAll()
				   .Where(x => x.RECORD_STATUS == RecordStatusConsts.Active && x.AUTH_STATUS == ApproveStatusConsts.Approve)
				   .OrderBy(x => x.MENU_ORDER)
				   .Select(x => new AppMenuDto()
				   {
					   Id = x.MENU_ID,
					   Icon = x.MENU_ICON,
					   Name = x.MENU_NAME,
					   PermissionName = x.MENU_PERMISSION,
					   Route = x.MENU_LINK,
					   Display = x.MENU_NAME,
					   ParentId = x.MENU_PARENT
				   })
				   .ToList();


			appMenus = appMenus.Where(x => permissions.Contains(x.PermissionName)).ToList();
			detailLoggerHelper.EndLog(key);

			return appMenus;
		}

		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.Search)]

		public async Task<PagedResultDto<TL_MENU_ENTITY>> TL_MENU_Search(TL_MENU_ENTITY input)
		{
			return await storeProcedureProvider.GetPagingData<TL_MENU_ENTITY>(CommonStoreProcedureConsts.TL_MENU_SEARCH, input);
		}

		//public async Task<FileDto> TL_MENU_ToExcel(TL_MENU_ENTITY input)
		//{
		//    input.MaxResultCount = -1;
		//    var result = await TL_MENU_Search(input);

		//    DataTable table = new DataTable();
		//    using (var reader = ObjectReader.Create(result.Items))
		//    {
		//        table.Load(reader);
		//    }

		//    ReportInfo reportInfo = new ReportInfo();

		//    reportInfo.PathName = "/COMMON/BC_THONGTINTRANG.xlsx";
		//    reportInfo.DataTable = table;
		//    reportInfo.TypeExport = FileTypeConst.Excel;

		//    return await asposeAppService.GetReport(reportInfo);
		//}


		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.Create)]
		public async Task<InsertResult> TL_MENU_Ins(TL_MENU_ENTITY input)
		{
			// sua
			input.MENU_PERMISSION = gAMSProCorePermissions.Prefix.Administration + "." + input.MENU_NAME_EL;
			SetAuditForInsert(input);
			var result = (await storeProcedureProvider
				.GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.TL_MENU_INS, input)).FirstOrDefault();

			cachingAppService.ClearPermissionAndRole();
			return result;
		}

		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.Update)]
		public async Task<InsertResult> TL_MENU_Upd(TL_MENU_ENTITY input)
		{
			// sua
			if (input.MENU_NAME_EL != gAMSProCorePermissions.Page.Menu)
			{
				RemovePermission(input.MENU_PERMISSION);
			}
			input.MENU_PERMISSION = gAMSProCorePermissions.Prefix.Administration + "." + input.MENU_NAME_EL;
			SetAuditForUpdate(input);

			if (input.MENU_NAME_EL == gAMSProCorePermissions.Page.Menu)
			{
				input.AUTH_STATUS = ApproveStatusConsts.Approve;
			}

			var result = (await storeProcedureProvider
				.GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.TL_MENU_UPD, input)).FirstOrDefault();

			cachingAppService.ClearPermissionAndRole();

			return result;
		}
		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.View)]

		public async Task<TL_MENU_ENTITY> TL_MENU_ById(int id)
		{
			var model = (await storeProcedureProvider.GetDataFromStoredProcedure<TL_MENU_ENTITY>(CommonStoreProcedureConsts.TL_MENU_BYID, new
			{
				MENU_ID = id
			})).FirstOrDefault();

			return model;
		}

		// sua
		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.Approve)]
		public async Task<CommonResult> TL_MENU_App(int id, string currentUserName)
		{
			var item = (await storeProcedureProvider
				.GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.TL_MENU_APP, new
				{
					P_MENU_ID = id,
					P_AUTH_STATUS = ApproveStatusConsts.Approve,
					P_CHECKER_ID = currentUserName,
					P_APPROVE_DT = GetCurrentDateTime()
				})).FirstOrDefault();
			cachingAppService.ClearPermissionAndRole();

			//await CreatePermission((await TL_MENU_ById(id)).MENU_NAME_EL);
			return item;
		}

		[CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Menu, gAMSProCorePermissions.Action.Delete)]
		public async Task<CommonResult> TL_MENU_Del(int id)
		{
			var result = (await storeProcedureProvider
				.GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.TL_MENU_DEL, new
				{
					MENU_ID = id
				})).FirstOrDefault();

			cachingAppService.ClearPermissionAndRole();

			return result;

		}
		#endregion

		#region Private Method

		private async Task CreatePermission(string menuName)
		{
			var permissionName = gAMSProCorePermissions.Prefix.Administration + "." + menuName;
			if (PermissionManager.GetPermissionOrNull(permissionName) == null)
			{
				var permission = await permissionAppHelper.CreatePermission(permissionName, menuName);
				var actions = typeof(gAMSProCorePermissions.Action)
				  .GetFields(BindingFlags.Public | BindingFlags.Static)
				  .Select(f => f.GetValue(null)).ToList();

				foreach (var action in actions)
				{
					var permissionActionName = permissionName + "." + action;
					var cPermission = permission.CreateChildPermission(permissionActionName, Lo(action.ToString()));
					await permissionAppHelper.AddToDictPermission(cPermission);
				}
			}
		}

		private void RemovePermission(string menuPermission)
		{
			var permission = PermissionManager.GetPermissionOrNull(menuPermission);
			if (permission != null)
			{
				permissionAppHelper.RemovePermission(menuPermission);

				var actions = typeof(gAMSProCorePermissions.Action)
				  .GetFields(BindingFlags.Public | BindingFlags.Static)
				  .Select(f => f.GetValue(null)).ToList();

				foreach (var action in actions)
				{
					var permissionActionName = menuPermission + "." + action;
					var removeMethod = PermissionManager.GetType().GetMethod(PermissionConst.RemovePermission);
					removeMethod.Invoke(PermissionManager, new object[] { permissionActionName });

					permission.RemoveChildPermission(permissionActionName);
				}
			}
		}

		private static ILocalizableString Lo(string name)
		{
			return new LocalizableString(name, gAMSProConsts.LocalizationSourceName);
		}

		#endregion


	}
}

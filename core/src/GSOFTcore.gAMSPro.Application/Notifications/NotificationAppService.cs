using Abp;
using Abp.Application.Services.Dto;
using Abp.Auditing;
using Abp.Authorization;
using Abp.Configuration;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Linq.Extensions;
using Abp.Notifications;
using Abp.Runtime.Session;
using Abp.UI;
using GSOFTcore.gAMSPro.Helper;
using GSOFTcore.gAMSPro.Notifications.Dto;
using GSOFTcore.gAMSPro.Procedures.Attributes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Notifications
{
	[AbpAuthorize]
	public class NotificationAppService : gAMSProAppServiceBase, INotificationAppService
	{
		private readonly INotificationDefinitionManager _notificationDefinitionManager;
		private readonly IUserNotificationManager _userNotificationManager;
		private readonly INotificationSubscriptionManager _notificationSubscriptionManager;
		private readonly IRepository<TenantNotificationInfo, Guid> _tenantNotificationRepository;
		private readonly IRepository<UserNotificationInfo, Guid> _userNotificationRepository;
		private readonly IDetailLoggerHelper detailLoggerHelper;

		public NotificationAppService(
			INotificationDefinitionManager notificationDefinitionManager,
			IUserNotificationManager userNotificationManager,
			INotificationSubscriptionManager notificationSubscriptionManager,
			IRepository<TenantNotificationInfo, Guid> tenantNotificationRepository,
			IDetailLoggerHelper detailLoggerHelper,
			IRepository<UserNotificationInfo, Guid> userNotificationRepository)
		{
			_notificationDefinitionManager = notificationDefinitionManager;
			_userNotificationManager = userNotificationManager;
			_notificationSubscriptionManager = notificationSubscriptionManager;
			_tenantNotificationRepository = tenantNotificationRepository;
			_userNotificationRepository = userNotificationRepository;
			this.detailLoggerHelper = detailLoggerHelper;
		}

		[DisableAuditing]
		public async Task<GetNotificationsOutput> GetUserNotifications(GetUserNotificationsInput input)
		{
			var key = this.detailLoggerHelper.StartLog("api/Notification/GetUserNotifications");
			var totalCount = 0;
			var unreadCount = 0;
			List<UserNotificationInfoWithNotificationInfo> userNoti = new List<UserNotificationInfoWithNotificationInfo>();

			var parameterInfos = new List<StoreParameterInfoDto>();
			parameterInfos.Add(new StoreParameterInfoDto()
			{
				PARAMETER_NAME = "@USER_ID"
			});
			parameterInfos.Add(new StoreParameterInfoDto()
			{
				PARAMETER_NAME = "@SkipCount"
			});
			parameterInfos.Add(new StoreParameterInfoDto()
			{
				PARAMETER_NAME = "@MaxResultCount"
			});

			var mulQuery = await storeProcedureProvider.GetMultiData2("GET_USER_NOTI", new
			{
				USER_ID = AbpSession.ToUserIdentifier().UserId,
				input.SkipCount,
				input.MaxResultCount
			}, (result) =>
			{
				var counter = result.Read().FirstOrDefault();
				if (counter != null)
				{
					totalCount = counter.COUNT_ALL ?? 0;
					unreadCount = counter.COUNT_STATE ?? 0;
				}
				userNoti = result.Read<dynamic>().ToList().Select(x =>
				{
					var userNotificationInfo = new UserNotificationInfo
					{
						Id = x.NoId ?? new Guid(),
						CreationTime = x.NoCreationTime ?? DateTime.Now,
						State = (UserNotificationState)(x.State ?? UserNotificationState.Read),
						TenantId = x.NoTenantId,
						TenantNotificationId = x.TenantNotificationId ?? new Guid(),
						UserId = x.UserId
					};

					var tenantNotificationInfo = new TenantNotificationInfo
					{
						Id = x.Id ?? new Guid(),
						CreationTime = x.CreationTime ?? DateTime.Now,
						CreatorUserId = x.CreatorUserId,
						Data = x.Data,
						DataTypeName = x.DataTypeName,
						EntityId = x.EntityId,
						EntityTypeAssemblyQualifiedName = x.EntityTypeAssemblyQualifiedName,
						EntityTypeName = x.EntityTypeName,
						NotificationName = x.NotificationName,
						Severity = (NotificationSeverity)(x.Severity ?? NotificationSeverity.Success),
						TenantId = x.TenantId
					};

					var o = new UserNotificationInfoWithNotificationInfo(userNotificationInfo, tenantNotificationInfo);
					return o;
				}).ToList();


				return true;
			}, parameterInfos);



			//         var userNotifications = Task.FromResult(userNoti.Select(
			//	a => new UserNotificationInfoWithNotificationInfo(a, null)
			//).ToList());
			var notifications = userNoti
						 .Select(un => un.ToUserNotification())
						 .ToList();

			this.detailLoggerHelper.EndLog(key);
			return new GetNotificationsOutput(totalCount, unreadCount, notifications);

		}

		[UnitOfWork]
		public virtual Task<List<UserNotificationInfoWithNotificationInfo>> GetUserNotificationsWithNotificationsAsync(UserIdentifier user, UserNotificationState? state = null, int skipCount = 0, int maxResultCount = int.MaxValue, DateTime? startDate = null, DateTime? endDate = null)
		{
			var query = from userNotificationInfo in _userNotificationRepository.GetAll()
						join tenantNotificationInfo in _tenantNotificationRepository.GetAll() on userNotificationInfo.TenantNotificationId equals tenantNotificationInfo.Id
						where userNotificationInfo.UserId == user.UserId
						orderby userNotificationInfo.State ascending, tenantNotificationInfo.CreationTime descending
						select new { userNotificationInfo, tenantNotificationInfo = tenantNotificationInfo };

			query = query.IgnoreQueryFilters();


			if (state.HasValue)
			{
				query = query.Where(x => x.userNotificationInfo.State == state.Value);
			}

			if (startDate.HasValue)
			{
				query = query.Where(x => x.tenantNotificationInfo.CreationTime >= startDate);
			}

			if (endDate.HasValue)
			{
				query = query.Where(x => x.tenantNotificationInfo.CreationTime <= endDate);
			}

			query = query.PageBy(skipCount, maxResultCount);

			var list = query.ToList();

			return Task.FromResult(list.Select(
				a => new UserNotificationInfoWithNotificationInfo(a.userNotificationInfo, a.tenantNotificationInfo)
			).ToList());
		}

		public async Task SetAllNotificationsAsRead()
		{
			await _userNotificationManager.UpdateAllUserNotificationStatesAsync(AbpSession.ToUserIdentifier(), UserNotificationState.Read);
		}

		public async Task SetNotificationAsRead(EntityDto<Guid> input)
		{
			var userNotification = await _userNotificationManager.GetUserNotificationAsync(AbpSession.TenantId, input.Id);
			if (userNotification.UserId != AbpSession.GetUserId())
			{
				throw new Exception(string.Format("Given user notification id ({0}) is not belong to the current user ({1})", input.Id, AbpSession.GetUserId()));
			}

			await _userNotificationManager.UpdateUserNotificationStateAsync(AbpSession.TenantId, input.Id, UserNotificationState.Read);
		}

		public async Task<GetNotificationSettingsOutput> GetNotificationSettings()
		{
			var output = new GetNotificationSettingsOutput
			{
				ReceiveNotifications = await SettingManager.GetSettingValueAsync<bool>(NotificationSettingNames.ReceiveNotifications)
			};

			//Get general notifications, not entity related notifications.
			var notificationDefinitions = (await _notificationDefinitionManager.GetAllAvailableAsync(AbpSession.ToUserIdentifier())).Where(nd => nd.EntityType == null);

			output.Notifications = ObjectMapper.Map<List<NotificationSubscriptionWithDisplayNameDto>>(notificationDefinitions);

			var subscribedNotifications = (await _notificationSubscriptionManager
				.GetSubscribedNotificationsAsync(AbpSession.ToUserIdentifier()))
				.Select(ns => ns.NotificationName)
				.ToList();

			output.Notifications.ForEach(n => n.IsSubscribed = subscribedNotifications.Contains(n.Name));

			return output;
		}

		public async Task UpdateNotificationSettings(UpdateNotificationSettingsInput input)
		{
			await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), NotificationSettingNames.ReceiveNotifications, input.ReceiveNotifications.ToString());

			foreach (var notification in input.Notifications)
			{
				if (notification.IsSubscribed)
				{
					await _notificationSubscriptionManager.SubscribeAsync(AbpSession.ToUserIdentifier(), notification.Name);
				}
				else
				{
					await _notificationSubscriptionManager.UnsubscribeAsync(AbpSession.ToUserIdentifier(), notification.Name);
				}
			}
		}

		public async Task DeleteNotification(EntityDto<Guid> input)
		{
			var notification = await _userNotificationManager.GetUserNotificationAsync(AbpSession.TenantId, input.Id);
			if (notification.UserId != AbpSession.GetUserId())
			{
				throw new UserFriendlyException(L("ThisNotificationDoesntBelongToYou"));
			}

			await _userNotificationManager.DeleteUserNotificationAsync(AbpSession.TenantId, input.Id);
		}
	}
}
using Collateral.gAMSPro.Consts;
using Newtonsoft.Json.Linq;
using OneSignalApi.Api;
using OneSignalApi.Model;
using System.IO;
using System.Threading.Tasks;
using Collateral.gAMSPro.Notifications.Dto;
using System.Collections.Generic;
using System;
using Serilog;
using Collateral.gAMSPro.Cache;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Collateral.gAMSPro.Configuration;

namespace Collateral.gAMSPro.Notifications
{
    public class OneSignalService : IOneSignalService
    {
        private readonly string _oneSignalAppId;
        private readonly DefaultApi _client;
        private readonly ICacheService _cacheService;
        private readonly IConfigurationRoot _appConfiguration;

        public OneSignalService(
            ICacheService cacheService,
            IHostingEnvironment env
        )
        {
            _appConfiguration = env.GetAppConfiguration();

            var basePath = _appConfiguration[CollateralConsts.ONE_SIGNAL_BASE_PATH];
            var accessToken = _appConfiguration[CollateralConsts.ONE_SIGNAL_ACCESS_TOKEN];
            var appId = _appConfiguration[CollateralConsts.ONE_SIGNAL_APP_ID];

            _oneSignalAppId = appId;

            _client = new DefaultApi(new OneSignalApi.Client.Configuration
            {
                BasePath = basePath,
                AccessToken = accessToken
            });
            _cacheService = cacheService;
        }

        #region Public Method
        public async Task<User> CreateUserAsync(string externalId)
        {
            try
            {
                var identity = new Dictionary<string, object> { { AliasLableConsts.EXTERNAL_ID, externalId } };
                var properties = new PropertiesObject
                {
                    Language = NotificationConsts.LANGUAGE,
                    TimezoneId = NotificationConsts.TIMEZONE_ID,
                    Country = NotificationConsts.COUNTRY
                };
                var user = new User(properties, identity);
                var response = await _client.CreateUserAsync(_oneSignalAppId, user);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while creating the user: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<InlineResponse201> CreateSubscriptionAsync(string externalId, CreateSubscriptionRequestBody subscription)
        {
            try
            {
                var response = await _client.CreateSubscriptionAsync(_oneSignalAppId, AliasLableConsts.EXTERNAL_ID, externalId, subscription);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while creating the subscription: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<User> GetUserAsync(string externalId)
        {
            try
            {
                var response = await _client.FetchUserAsync(_oneSignalAppId, AliasLableConsts.EXTERNAL_ID, externalId);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while fetching the user: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<string> GetOneSignalId(string username)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetOneSignalIdByUsername(username);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<string>(cacheKey);

            if (result == null)
            {
                var user = await GetUserAsync(username);
                var oneSignalId = user.Identity["onesignal_id"].ToString();

                result = oneSignalId;

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task DeleteUserAsync(string aliasId)
        {
            try
            {
                await _client.DeleteUserAsync(_oneSignalAppId, AliasLableConsts.EXTERNAL_ID, aliasId);
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while deleting the user: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<CreateNotificationSuccessResponse> CreateNotificationAsync(Notification input)
        {
            try
            {
                var notification = await _client.CreateNotificationAsync(input);
                Log.Information("Notification: {cc}", notification);
                return notification;
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while sending the notification: {Message}", ex.Message);
                throw;
            }
        }

        public Notification CreateNotificationsTemplate(RequestNotificationTemplateDto input)
        {
            input.OneSignalAppId = _oneSignalAppId;

            switch(input.NotificationType)
            {
                case NotificationType.DistributeProcess:
                    return NotificationTemplate.DistributeProcess(input);
                case NotificationType.CancelDistributeProcess:
                    return NotificationTemplate.CancelDistributeProcess(input);
                default:
                    return NotificationTemplate.DistributeProcess(input);
            }
        }
        #endregion
    }
}

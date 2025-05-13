using Collateral.gAMSPro.Consts;

namespace Collateral.gAMSPro.Cache
{
    public static class CacheKeys
    {
        // Action
        public static string GetActionEntityListFilterKey(string filter) => $"{CacheKeysConst.ACTION}_{CacheKeysConst.ENTITY}_{CacheKeysConst.LIST}_{filter}";
        public static string GetActionEntityByIdKey(int id) => $"{CacheKeysConst.ACTION}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetActionEntityByNameKey(string actionName) => $"{CacheKeysConst.ACTION}_{CacheKeysConst.ENTITY}_{CacheKeysConst.BY}_{CacheKeysConst.NAME}_{actionName}";
        public static string GetActionByProcessIdKey(string parameters) => $"{CacheKeysConst.ACTION}_{CacheKeysConst.BY}_{CacheKeysConst.PROCESS}_{parameters}";

        // Action Role
        public static string GetActionRoleListFilterKey(string filter) => $"{CacheKeysConst.ACTION_ROLE}_{CacheKeysConst.LIST}_{filter}";

        // Process Request
        public static string GetProcessRequestByIdKey(string parameters) => $"{CacheKeysConst.PROCESS_REQUEST}_{parameters}";
        public static string GetProcessRequestNumberKey(string parameters) => $"{CacheKeysConst.PROCESS_REQUEST}_{CacheKeysConst.NUMS}_{parameters}";
        public static string GetProcessRequestListFilterKey(string filter) => $"{CacheKeysConst.PROCESS_REQUEST}_{CacheKeysConst.LIST}_{filter}";
        public static string GetHistoryByProcessIdKey(int processId) => $"{CacheKeysConst.PROCESS_REQUEST_HISTORY}_{processId}";

        // Process History
        public static string GetProcessHistoryListFilterKey(int reqId, string filter) => $"{CacheKeysConst.PROCESS_HISTORY}_{CacheKeysConst.BY}_{CacheKeysConst.REQUEST}_{reqId}_{CacheKeysConst.LIST}_{filter}";

        // Cluster
        public static string GetClusterListFilterKey(string filter) => $"{CacheKeysConst.CLUSTER}_{CacheKeysConst.ENTITY}_{CacheKeysConst.LIST}_{filter}";
        public static string GetClusterByIdKey(int id) => $"{CacheKeysConst.CLUSTER}_{id}";
        public static string GetClusterEntityByIdKey(int id) => $"{CacheKeysConst.CLUSTER}_{CacheKeysConst.ENTITY}_{id}";

        // Location
        public static string GetAllLocationEntityKey() => $"{CacheKeysConst.LOCATION}_{CacheKeysConst.ENTITY}";
        public static string GetLocationEntityByIdKey(int id) => $"{CacheKeysConst.LOCATION}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetLocationNameListKey() => $"{CacheKeysConst.LOCATION}_{CacheKeysConst.NAME}_{CacheKeysConst.LIST}";
        public static string GetLocationListFilterKey(string filter) => $"{CacheKeysConst.LOCATION}_{CacheKeysConst.ENTITY}_{CacheKeysConst.LIST}_{filter}";

        // Unit
        public static string GetUnitByIdKey(int id) => $"{CacheKeysConst.UNIT}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetUnitNameListKey() => $"{CacheKeysConst.UNIT}_{CacheKeysConst.NAME}_{CacheKeysConst.LIST}";
        public static string GetUnitListFilterKey(string filter) => $"{CacheKeysConst.UNIT}_{CacheKeysConst.LIST}_{filter}";
        public static string GetUnitEntityByClusterIdKey(int clusterId) => $"{CacheKeysConst.UNIT}_{CacheKeysConst.ENTITY}_{CacheKeysConst.BY}_{CacheKeysConst.CLUSTER}_{clusterId}";

        // Employee
        public static string GetALLEmployeeEntityKey() => $"{CacheKeysConst.EMPLOYEE}_{CacheKeysConst.ENTITY}";
        public static string GetEmployeeEntityByIdKey(int id) => $"{CacheKeysConst.EMPLOYEE}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetEmployeeListFilterKey(string filter) => $"{CacheKeysConst.EMPLOYEE}_{CacheKeysConst.LIST}_{filter}";

        // Process Step
        public static string GetProcessStepEntityByIdKey(int id) => $"{CacheKeysConst.PROCESS_STEP}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetProcessStepByIdKey(int id) => $"{CacheKeysConst.PROCESS_STEP}_{id}";
        public static string GetProcessStepNameListKey() => $"{CacheKeysConst.PROCESS_STEP}_{CacheKeysConst.NAME}_{CacheKeysConst.LIST}";
        public static string GetProcessStepByProcessIdKey(int processId) => $"{CacheKeysConst.PROCESS_STEP}_{CacheKeysConst.BY}_{CacheKeysConst.PROCESS}_{processId}";
        public static string GetProcessStepByProcessRequestTypeIdKey(int reqTypeId) => $"{CacheKeysConst.PROCESS_STEP}_{CacheKeysConst.BY}_{CacheKeysConst.PROCESS_STEP_REQUEST_TYPE}_{reqTypeId}";
        public static string GetProcessStepListFilterKey(string filter) => $"{CacheKeysConst.PROCESS_STEP}_{CacheKeysConst.ENTITY}_{CacheKeysConst.LIST}_{filter}";

        // Process Step Action
        public static string GetProcessStepActionByStepIdKey(int stepId) => $"{CacheKeysConst.PROCESS_STEP_ACTION}_{CacheKeysConst.ENTITY}_{CacheKeysConst.BY}_{CacheKeysConst.PROCESS_STEP}_{stepId}";
        public static string GetProcessStepActionListFilterKey(string filter) => $"{CacheKeysConst.PROCESS_STEP_ACTION}_{CacheKeysConst.LIST}_{filter}";

        // Reason
        public static string GetReasonByIdKey(int id) => $"{CacheKeysConst.REASON}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetReasonByActionIdKey(int actionId) => $"{CacheKeysConst.REASON}_{CacheKeysConst.BY}_{CacheKeysConst.ACTION}_{actionId}";
        public static string GetReasonListFilterKey(string filter) => $"{CacheKeysConst.REASON}_{CacheKeysConst.LIST}_{filter}";

        // Request Type
        public static string GetRequestTypeOriginByIdKey(int id) => $"{CacheKeysConst.REQUEST_TYPE}_{CacheKeysConst.ENTITY}_{CacheKeysConst.ORIGIN}_{id}";
        public static string GetRequestTypeEntityByIdKey(int id) => $"{CacheKeysConst.REQUEST_TYPE}_{CacheKeysConst.ENTITY}_{id}";
        public static string GetRequestTypeNameListKey() => $"{CacheKeysConst.REQUEST_TYPE}_{CacheKeysConst.NAME}_{CacheKeysConst.LIST}";
        public static string GetRequestTypeEntityListFilterKey(string filter) => $"{CacheKeysConst.REQUEST_TYPE}_{CacheKeysConst.ENTITY}_{CacheKeysConst.LIST}_{filter}";

        // One Signal
        public static string GetOneSignalIdByUsername(string username) => $"{CacheKeysConst.ONE_SIGNAL}_{CacheKeysConst.BY}_{CacheKeysConst.USERNAME}_{username}";

        // Machine Learning
        public static string GetPredictedRequestsKey(string filter) => $"{CacheKeysConst.REQUEST}_{CacheKeysConst.PREDICTION}_{filter}";
        public static string GetSuggestLocationsKey(string filter) => $"{CacheKeysConst.LOCATION}_{CacheKeysConst.SUGGESTION}_{filter}";
        public static string GetSuggestEmployeesKey(string filter) => $"{CacheKeysConst.EMPLOYEE}_{CacheKeysConst.SUGGESTION}_{filter}";

        // Time Off
        public static string GetTimeOffListFilterKey(string filter) => $"{CacheKeysConst.TIME_OFF}_{CacheKeysConst.LIST}_{filter}";
        public static string GetTimeOffByIdKey(int id) => $"{CacheKeysConst.TIME_OFF}_{id}";
        // public static string GetTimeOffByEmployeeIdKey(int employeeId) => $"{CacheKeysConst.TIME_OFF}_{CacheKeysConst.BY}_{CacheKeysConst.EMPLOYEE}_{employeeId}";
    }
}

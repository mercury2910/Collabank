using AutoMapper;
using Collateral.gAMSPro.Models;

namespace Collateral.gAMSPro
{
    internal static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {
            // Request Type
            configuration.CreateMap<TSDB_REQUESTTYPE, RequestTypes.Dto.RequestTypeEntity>();
            configuration.CreateMap<RequestTypes.Dto.CreateRequestTypeDto, TSDB_REQUESTTYPE>();
            configuration.CreateMap<RequestTypes.Dto.UpdateRequestTypeDto, TSDB_REQUESTTYPE>();

            // Request
            configuration.CreateMap<TSDB_REQUEST, Requests.Dto.RequestEntity>();
            configuration.CreateMap<Requests.Dto.CreateRequestDto, TSDB_REQUEST>();
            configuration.CreateMap<Requests.Dto.UpdateRequestDto, TSDB_REQUEST>();
            configuration.CreateMap<Requests.Dto.RequestFilterDto, Requests.Dto.GetRequestListFilterDto>();

            // Process
            configuration.CreateMap<TSDB_PROCESS, Process.Dto.ProcessEntity>();
            configuration.CreateMap<Process.Dto.CreateProcessDto, TSDB_PROCESS>();

            // ProcessStepRequestType
            configuration.CreateMap<TSDB_PROCESS_STEP_REQUESTTYPE, ProcessStepRequestTypes.Dto.ProcessStepRequestTypeEntity>();
            configuration.CreateMap<ProcessStepRequestTypes.Dto.CreateProcessStepRequestTypeDto, TSDB_PROCESS_STEP_REQUESTTYPE>();

            // ProcessStepAction
            configuration.CreateMap<TSDB_PROCESS_STEP_ACTION, ProcessStepActions.Dto.ProcessStepActionEntity>();
            configuration.CreateMap<ProcessStepActions.Dto.CreateProcessStepActionDto, TSDB_PROCESS_STEP_ACTION>();

            // Process History
            configuration.CreateMap<ProcessHistory.Dto.CreateProcessHistoryDto, TSDB_PROCESS_HISTORY>();

            // Status
            configuration.CreateMap<TSDB_STATUS, Status.Dto.StatusEntity>();
            configuration.CreateMap<Status.Dto.CreateStatusDto, TSDB_STATUS>();
            configuration.CreateMap<Status.Dto.UpdateStatusDto, TSDB_STATUS>();

            // Location
            configuration.CreateMap<TSDB_LOCATION, Locations.Dto.LocationEntity>();
            configuration.CreateMap<Locations.Dto.CreateLocationDto, TSDB_LOCATION>();
            configuration.CreateMap<Locations.Dto.UpdateLocationDto, TSDB_LOCATION>();

            // Employee
            configuration.CreateMap<TSDB_EMPLOYEE, Employee.Dto.EmployeeEntity>();
            configuration.CreateMap<Employee.Dto.CreateEmployeeDto, TSDB_EMPLOYEE>();
            configuration.CreateMap<Employee.Dto.UpdateEmployeeDto, TSDB_EMPLOYEE>();

            // Cluster
            configuration.CreateMap<TSDB_CLUSTER, Clusters.Dto.ClusterEntity>();
            configuration.CreateMap<Clusters.Dto.CreateClusterDto, TSDB_CLUSTER>();
            configuration.CreateMap<Clusters.Dto.UpdateClusterDto, TSDB_CLUSTER>();

            // Unit
            configuration.CreateMap<TSDB_UNIT, Units.Dto.UnitEntity>();

            // Employee
            configuration.CreateMap<TSDB_EMPLOYEE, Employee.Dto.EmployeeEntity>();

            // Process Step
            configuration.CreateMap<TSDB_PROCESS_STEP, ProcessSteps.Dto.ProcessStepEntity>();
            configuration.CreateMap<ProcessSteps.Dto.CreateProcessStepDto, TSDB_PROCESS_STEP>();
            configuration.CreateMap<ProcessSteps.Dto.UpdateProcessStepDto, TSDB_PROCESS_STEP>();

            // Action
            configuration.CreateMap<TSDB_ACTION, Actions.Dto.ActionEntity>();
            configuration.CreateMap<Actions.Dto.CreateActionDto, TSDB_ACTION>();
            configuration.CreateMap<Actions.Dto.UpdateActionDto, TSDB_ACTION>();

            // Action Role
            configuration.CreateMap<TSDB_ACTION_ROLE, ActionRoles.Dto.ActionRoleEntity>();
            configuration.CreateMap<ActionRoles.Dto.CreateActionRoleDto, TSDB_ACTION_ROLE>();

            // Unit
            configuration.CreateMap<TSDB_UNIT, Units.Dto.UnitEntity>();
            configuration.CreateMap<Units.Dto.CreateUnitDto, TSDB_UNIT>();
            configuration.CreateMap<Units.Dto.UpdateUnitDto, TSDB_UNIT>();

            // Reason
            configuration.CreateMap<TSDB_REASON, Reasons.Dto.ReasonEntity>();
            configuration.CreateMap<Reasons.Dto.CreateReasonDto, TSDB_REASON>();
            configuration.CreateMap<Reasons.Dto.UpdateReasonDto, TSDB_REASON>();

            // Notification
            configuration.CreateMap<Notifications.Dto.CreateNotificationDto, TSDB_NOTIFICATION>();

            // Process Request
            configuration.CreateMap<ProcessRequests.Dto.ProcessRequestFilterDto, ProcessRequests.Dto.GetProcessRequestListFilterDto>();

            // Time Off
            configuration.CreateMap<TSDB_TIME_OFF, TimeOffs.Dto.TimeOffEntity>();
            configuration.CreateMap<TimeOffs.Dto.CreateTimeOffDto, TSDB_TIME_OFF>(); 
            configuration.CreateMap<TimeOffs.Dto.UpdateTimeOffDto, TSDB_TIME_OFF>();
        }
    }
}

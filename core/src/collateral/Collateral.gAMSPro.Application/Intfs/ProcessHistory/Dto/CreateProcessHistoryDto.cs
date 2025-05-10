using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.ProcessHistory.Dto
{
    public class CreateProcessHistoryDto : IHasCreationTime
    {
        public int ReqId { get; set; }
        public int ReqTypeId { get; set; }
        public int ProcessId { get; set; }
        public int LocationId { get; set; }
        public int ExecEmployeeId { get; set; }
        public int? ReqUnitId { get; set; }
        public int? ExecUnitId { get; set; }
        public string Updater { get; set; }
        public int StepId { get; set; }
        public int PreStatusId { get; set; }
        public int PostStatusId { get; set; }
        public int ActionId { get; set; }
        public DateTime? ExecTime { get; set; }
        public DateTime? RequiredCompletionTime { get; set; }
        public string Position { get; set; }
        public int? ReasonId { get; set; }
        public string ReasonContent { get; set; }
        public List<string> Images { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;

        public CreateProcessHistoryDto(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto action) 
        {
            ReqId = process.ReqId;
            ReqTypeId = process.ReqTypeId;
            ProcessId = process.Id;
            LocationId = process.LocationId;
            ExecEmployeeId = process.ExecEmployeeId;
            ExecUnitId = process.ExecUnitId;
            Updater = action.Updater;
            StepId = processStepAction.StepId;
            PostStatusId = processStepAction.PostStatusId;
            ActionId = processStepAction.ActionId;
            ExecTime = process.ExecTime;
            RequiredCompletionTime = process.RequiredCompletionTime;
            Position = action.Coordinates;
            ReasonId = action.ReasonId; 
            ReasonContent = action.ReasonContent;
            Images = action.Images;
            if (process.StatusId.HasValue)
            {
                PreStatusId = process.StatusId.Value;
            }
        }
    }
}

using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Units.Dto;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Clusters.Dto
{
    public class GetClusterDto
    {
        public int Id { get; set; }
        public string ClusterCode { get; set; }
        public string ClusterName { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
        public List<UnitEntity> Units { get; set; }
        public List<EmployeeEntity> Employees { get; set; }

        public GetClusterDto(ClusterEntity cluster, List<UnitEntity> units, List<EmployeeEntity> employees)
        {
            Id = cluster.Id;
            ClusterCode = cluster.ClusterCode;
            ClusterName = cluster.ClusterName;
            Notes = cluster.Notes;
            RecordStatus = cluster.RecordStatus;
            MakerId = cluster.MakerId;
            AuthStatus = cluster.AuthStatus;
            CheckerId = cluster.CheckerId;
            ApprovalTime = cluster.ApprovalTime;
            CreationTime = cluster.CreationTime;
            LastModificationTime = cluster.LastModificationTime;
            Units = units;
            Employees = employees;
        }
    }
}


using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Editions.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.MultiTenancy.Dto
{
    public class GetTenantFeaturesEditOutput
    {
        public List<NameValueDto> FeatureValues { get; set; }

        public List<FlatFeatureDto> Features { get; set; }
    }
}
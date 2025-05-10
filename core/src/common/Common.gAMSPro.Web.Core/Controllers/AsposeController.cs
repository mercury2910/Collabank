using Common.gAMSPro.Intfs.AsposeSample;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Report.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class AsposeController : CoreAmsProControllerBase
    {
        private readonly IAsposeAppService asposeAppService;

        public AsposeController(IAsposeAppService asposeAppService)
        {
            this.asposeAppService = asposeAppService;
        }

        [HttpPost]
        public async Task<FileDto> GetReport([FromBody]ReportInfo info)
        {
            return await asposeAppService.GetReport(info);
        }

        [HttpPost]
        public async Task<FileDto> GetReportMultiSheet([FromBody] ReportInfo info)
        {
            return await asposeAppService.GetReportMultiSheet(info);
        }


        [HttpPost]
        public FileDto GetReportFromHTML([FromBody]ReportHtmlInfo info)
        {
            return asposeAppService.GetReportFromHTML(info);
        }
        [HttpPost]
        public async Task<List<ReportTable>> GetDataFromStore([FromBody]ReportInfo store)
        {
            return await asposeAppService.GetDataFromStore(store);
        }
        [HttpPost]
        public async Task<FileDto> GetReportCustomFomart([FromBody]ReportInfo info)
        {
            return await asposeAppService.GetReportCustomFomart(info);
        }

        [HttpPost]
        public async Task<FileDto> GetReport_BCKH_CustomFomart([FromBody]ReportInfo info)
        {
            return await asposeAppService.GetReport_BCKH_CustomFomart(info);
        }
        [HttpPost]
        public async Task<byte[]> GetFileFromStore([FromBody] ReportInfo store)
        {
            return await asposeAppService.GetFileFromStore(store);
        }
    }
}

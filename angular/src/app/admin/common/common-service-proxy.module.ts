import { AbpHttpInterceptor } from '@abp/abpHttpInterceptor';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { NgModule } from '@angular/core';
import * as ApiServiceProxies from '../../../shared/service-proxies/service-proxies'
import { PreviewTemplateService } from './preview-template/preview-template.service';
import { AccentsCharService } from '../core/ultils/accents-char.service';

@NgModule({
    providers: [
        ApiServiceProxies.AppMenuServiceProxy,
        ApiServiceProxies.TlUserServiceProxy,
        ApiServiceProxies.AppPermissionServiceProxy,
        ApiServiceProxies.DeptGroupServiceProxy,
        ApiServiceProxies.SupplierTypeServiceProxy,
        ApiServiceProxies.SupplierServiceProxy,
        ApiServiceProxies.GoodsTypeServiceProxy,
        ApiServiceProxies.UnitServiceProxy,
        ApiServiceProxies.GoodsServiceProxy,
        ApiServiceProxies.TSDB_LocationServiceProxy,
        ApiServiceProxies.TSDB_StatusServiceProxy,
        ApiServiceProxies.TSDB_RequestServiceProxy,
        ApiServiceProxies.TSDB_ProcessServiceProxy,
        ApiServiceProxies.TSDB_RequestTypeServiceProxy,
        ApiServiceProxies.EmployeeServiceProxy,
        ApiServiceProxies.InsuCompanyServiceProxy,
        ApiServiceProxies.ModelServiceProxy,
        ApiServiceProxies.CarTypeServiceProxy,
        ApiServiceProxies.AllCodeServiceProxy,
        ApiServiceProxies.WorkflowServiceProxy,
        ApiServiceProxies.SysParametersServiceProxy,
        ApiServiceProxies.UltilityServiceProxy,
        ApiServiceProxies.GoodsTypeRealServiceProxy,
        ApiServiceProxies.WfDefinitionServiceProxy,
        ApiServiceProxies.ReportTemplateServiceProxy,
        ApiServiceProxies.CmUserServiceProxy,
        ApiServiceProxies.BranchHDServiceProxy,
        ApiServiceProxies.TermServiceProxy,
        ApiServiceProxies.AttachFileServiceProxy,
        ApiServiceProxies.AccountKTServiceProxy,
        ApiServiceProxies.SecurInfoServiceProxy,
        //TienLee
        ApiServiceProxies.DashboardServiceProxy,
        //luatndv
        ApiServiceProxies.AreaServiceProxy,
        ApiServiceProxies.TSDB_UnitServiceProxy,
        ApiServiceProxies.TSDB_EmployeeServiceProxy,
        ApiServiceProxies.TSDB_ActionServiceProxy,
        ApiServiceProxies.TSDB_ReasonServiceProxy,
        ApiServiceProxies.TSDB_ProcessStepServiceProxy,
        ApiServiceProxies.TSDB_ProcessStepActionServiceProxy,
        ApiServiceProxies.TSDB_ActionRoleServiceProxy,
        ApiServiceProxies.TSDB_ProcessStepRequestTypeServiceProxy,
        ApiServiceProxies.TSDB_ClusterServiceProxy,
        ApiServiceProxies.TSDB_ChartByClusterServiceProxy,
        ApiServiceProxies.TSDB_ChartByRequestTypeServiceProxy,
        ApiServiceProxies.TSDB_ReportServiceProxy,
        ApiServiceProxies.TSDB_NumberOfRequestsByChartRequestServiceProxy,
        ApiServiceProxies.TSDB_TimeOffServiceProxy,
        PreviewTemplateService,
        AccentsCharService,
       { provide: HTTP_INTERCEPTORS, useClass: AbpHttpInterceptor, multi: true }
    ]
})
export class CommonServiceProxyModule { }

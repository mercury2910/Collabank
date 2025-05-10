using AutoMapper;
using Common.gAMSPro.Models;
namespace Common.gAMSPro
{
    internal static class CustomDtoMapper
    {
        public static void CreateMappings(IMapperConfigurationExpression configuration)
        {
            configuration.CreateMap<CM_BRANCH, Branchs.Dto.CM_BRANCH_ENTITY>();
            configuration.CreateMap<TL_MENU, AppMenus.Dto.TL_MENU_ENTITY>();
            configuration.CreateMap<CM_DEPARTMENT, Departments.Dto.CM_DEPARTMENT_ENTITY>();
            configuration.CreateMap<CM_REGION, Regions.Dto.CM_REGION_ENTITY>();
            configuration.CreateMap<CM_DEPT_GROUP, DeptGroups.Dto.CM_DEPT_GROUP_ENTITY>();
            configuration.CreateMap<CM_SUPPLIERTYPE, SupplierTypes.Dto.CM_SUPPLIERTYPE_ENTITY>();
            configuration.CreateMap<CM_SUPPLIER, Suppliers.Dto.CM_SUPPLIER_ENTITY>();
            configuration.CreateMap<CM_GOODSTYPE, GoodsTypes.Dto.CM_GOODSTYPE_ENTITY>();
            configuration.CreateMap<CM_GOODSTYPE_REAL, GoodsTypeReals.Dto.CM_GOODSTYPE_REAL_ENTITY>();
            configuration.CreateMap<CM_WORKFLOW, Workflows.Dto.CM_WORKFLOW_ENTITY>();
            configuration.CreateMap<CM_UNIT, Units.Dto.CM_UNIT_ENTITY>();
            configuration.CreateMap<CM_GOODS, Goodss.Dto.CM_GOODS_ENTITY>();
            configuration.CreateMap<CM_DIVISION, Divisions.Dto.CM_DIVISION_ENTITY>();
            configuration.CreateMap<CM_EMPLOYEE, Employees.Dto.CM_EMPLOYEE_ENTITY>();
            configuration.CreateMap<CM_INSU_COMPANY, InsuCompanies.Dto.CM_INSU_COMPANY_ENTITY>();
            configuration.CreateMap<CM_MODEL, Models.Dto.CM_MODEL_ENTITY>();
            configuration.CreateMap<CM_CAR_TYPE, CarTypes.Dto.CM_CAR_TYPE_ENTITY>();
            configuration.CreateMap<CM_ALLCODE, AllCodes.Dto.CM_ALLCODE_ENTITY>();
            configuration.CreateMap<SYS_PARAMETERS, SysParameters.Dto.SYS_PARAMETERS_ENTITY>();
            configuration.CreateMap<CM_REPORT_TEMPLATE, Intfs.ReportTemplate.Dto.CM_REPORT_TEMPLATE_ENTITY>();
            configuration.CreateMap<CM_REPORT_TEMPLATE_DETAIL, Intfs.ReportTemplate.Dto.CM_REPORT_TEMPLATE_DETAIL_ENTITY>();
        }
    }
}
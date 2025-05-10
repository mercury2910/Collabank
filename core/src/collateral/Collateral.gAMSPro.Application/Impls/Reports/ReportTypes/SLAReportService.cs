using Abp.Domain.Entities;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.CoreModule.Utils;
using Collateral.gAMSPro.Dtos.Dto;
using Collateral.gAMSPro.Reports.Dto;
using Collateral.gAMSPro.Reports.Report;
using Collateral.gAMSPro.RequestTypes;
using GSOFTcore.gAMSPro.Dto;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reports
{
    public class SLAReportService : gAMSProCollateralAppServiceBase, ISLAReportService
    {

        private readonly IRequestTypeService _requestTypeService;
        private const int StartRow = 2;

        public SLAReportService(IRequestTypeService requestTypeService)
        {
            _requestTypeService = requestTypeService;
        }

        #region Public method
        public async Task<FileDto> GetSLAReport(ReportSLAFilter filter)
        {
            var headers = GetHeaders(filter);
            var employeeData = await GetDataAfterEmployee(filter);
            var clusterData = await GetDataAfterCluster(filter);

            return CreateExcelPackage(
                $"BAO_CAO_TI_LE_DAT_SLA_{Guid.NewGuid()}.xlsx",
                excelPackage =>
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add("Workflow");
                    worksheet.OutLineApplyStyle = true;

                    CreateHeaders(worksheet, headers);
                    InsertData(worksheet, headers, filter, clusterData, employeeData);

                    ApplyBorderToCells(worksheet);
                    worksheet.Cells.AutoFitColumns();

                    int totalColumns = headers.Count;

                    InsertTitle(worksheet, totalColumns);
                    InsertSubtitle(worksheet, filter, totalColumns);
                });
        }
        #endregion

        #region Private method
        private void ApplyBorderToCells(ExcelWorksheet worksheet)
        {
            var dataRange = worksheet.Cells[worksheet.Dimension.Address];
            dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        }

        private void InsertTitle(ExcelWorksheet worksheet, int totalColumns)
        {
            worksheet.InsertRow(1, 1);
            var titleCell = worksheet.Cells["A1"];

            titleCell.Value = "BÁO CÁO TỈ LỆ ĐẠT SLA CỦA CÁN BỘ HTTDLĐ";

            var titleRange = worksheet.Cells[$"A1:{(char)('A' + totalColumns - 1)}1"];
            titleRange.Merge = true;

            titleRange.Style.Font.Bold = true;
            titleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            titleRange.Style.Font.Size = 16;
        }

        private void InsertSubtitle(ExcelWorksheet worksheet, ReportSLAFilter filter, int totalColumns)
        {
            worksheet.InsertRow(2, 1);
            var subtitleCell = worksheet.Cells["A2"];

            subtitleCell.Value = $"Năm {filter.ReportYear}";

            var subtitleRange = worksheet.Cells[$"A2:{(char)('A' + totalColumns - 1)}2"];
            subtitleRange.Merge = true;

            subtitleRange.Style.Font.Bold = true;
            subtitleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            subtitleRange.Style.Font.Size = 12;

            worksheet.InsertRow(3, 1);
        }

        private List<string> GetHeaders(ReportSLAFilter filter)
        {
            var stt = "STT";
            var execUnit = "Đơn vị thực hiện";
            var compYear = $"Năm {filter.ComparisonYear}";

            var headers = new List<string>
            {
                stt,
                execUnit,
                compYear
            };

            for (int i = 1; i <= 12; i++)
            {
                if(i < 10)
                {
                    headers.Add($"0{i}/{filter.ReportYear}");
                } else
                {
                    headers.Add($"{i}/{filter.ReportYear}");
                }
                
            }

            return headers;
        }


        private void CreateHeaders(ExcelWorksheet worksheet, List<string> headers)
        {
            int currentColumn = 1;
            foreach (var header in headers)
            {
                var cell = worksheet.Cells[1, currentColumn];
                cell.Value = header;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Font.Bold = true;
                cell.Style.WrapText = true; // Add this line to enable text wrapping
                currentColumn++;
            }
        }


        private async Task<List<SLAClusterReport>> GetDataAfterCluster(ReportSLAFilter filter)
        {
            var SLAs = await storeProcedureProvider
                .GetDataFromStoredProcedure<SLAClusterDto>(collateralStoreProcedureConsts.TSDB_REPORT_SLACluster, filter);

            List<SLAClusterReport> result = new List<SLAClusterReport>();
            foreach (var sla in SLAs)
            {
                Dictionary<int, int> SLAReport = new Dictionary<int, int>()
                    {
                        {1, sla.JanuarySLA}, // January
                        {2, sla.FebruarySLA}, // February
                        {3, sla.MarchSLA}, // March
                        {4, sla.AprilSLA}, // April
                        {5, sla.MaySLA}, // May
                        {6, sla.JuneSLA}, // June
                        {7, sla.JulySLA}, // July
                        {8, sla.AugustSLA}, // August
                        {9, sla.SeptemberSLA}, // September
                        {10, sla.OctoberSLA}, // October
                        {11, sla.NovemberSLA}, // November
                        {12, sla.DecemberSLA}  // December
                    };
                result.Add(new SLAClusterReport
                {
                    ClusterName = sla.ClusterName,
                    SLAMonths = SLAReport,
                    SLACompYear = sla.SLACompYear
                });
            }
            return result;
        }


        private async Task<List<SLAEmpReport>> GetDataAfterEmployee(ReportSLAFilter filter)
        {
            var SLAs = await storeProcedureProvider
                .GetDataFromStoredProcedure<SLAEmpDto>(collateralStoreProcedureConsts.TSDB_REPORT_SLAEmpReport, filter);

            List<SLAEmpReport> result = new List<SLAEmpReport>();
            foreach (var sla in SLAs)
            {
                Dictionary<int, int> SLAReport = new Dictionary<int, int>()
                    {
                        {1, sla.JanuarySLA}, // January
                        {2, sla.FebruarySLA}, // February
                        {3, sla.MarchSLA}, // March
                        {4, sla.AprilSLA}, // April
                        {5, sla.MaySLA}, // May
                        {6, sla.JuneSLA}, // June
                        {7, sla.JulySLA}, // July
                        {8, sla.AugustSLA}, // August
                        {9, sla.SeptemberSLA}, // September
                        {10, sla.OctoberSLA}, // October
                        {11, sla.NovemberSLA}, // November
                        {12, sla.DecemberSLA}  // December
                    };
                result.Add(new SLAEmpReport
                {
                    ClusterName = sla.ClusterName,
                    ExecEmpName = sla.ExecEmpName,
                    SLAMonths = SLAReport,
                    SLACompYear = sla.SLACompYear
                });
            }
            return result;
        }

        private void InsertData(
            ExcelWorksheet worksheet,
            List<string> headers,
            ReportSLAFilter filter,
            List<SLAClusterReport> clusterData,
            List<SLAEmpReport> employeeData
        )
        {
            int row = StartRow;  // Assuming data starts from row 3

            // Insert data for each cluster
            for (int stt = 1; stt <= clusterData.Count(); stt++)
            {
                row = InsertDataAfterEntity(worksheet, clusterData, headers, filter, row, clusterData[stt - 1].ClusterName, d => d.ClusterName, true, true);
                row = InsertDataAfterEntity(worksheet, employeeData, headers, filter, row, clusterData[stt - 1].ClusterName, d => d.ExecEmpName);
            }
        }
        #endregion

        #region Ulti Function
        private Dictionary<string, int> InitializeHeaderColumns(List<string> headers)
        {
            Dictionary<string, int> headerColumns = new Dictionary<string, int>();

            // Initialize the column positions for subheaders
            for (int i = 0; i < headers.Count; i++)
            {
                headerColumns[headers[i]] = i + 1;  // +1 because Excel columns are 1-indexed
            }
            return headerColumns;
        }

        private void SetCellValueAndAlignment(ExcelWorksheet worksheet, int row, int column, dynamic value, bool isBold = false, ExcelHorizontalAlignment alignment = ExcelHorizontalAlignment.Center)
        {
            var cell = worksheet.Cells[row, column];
            cell.Value = value;
            cell.Style.HorizontalAlignment = alignment;
            cell.Style.Font.Bold = isBold;
        }

        private int InsertDataAfterEntity<T>(
            ExcelWorksheet worksheet,
            List<T> entities,
            List<string> headers,
            ReportSLAFilter filter,
            int row,
            string clusterName,
            Func<T, string> getName,
            bool convertSttToRoman = false,
            bool isBold = false
        ) where T : SLAReport
        {
            var entitiesInCurrentCluster = entities.Where(e => e.ClusterName == clusterName).ToList();
            var headerColumns = InitializeHeaderColumns(headers);

            for (int stt = 1; stt <= entitiesInCurrentCluster.Count(); stt++)
            {
                var entity = entitiesInCurrentCluster[stt - 1];
                dynamic sttValue = convertSttToRoman ? UtilsFunctions.IntToRoman(stt) : stt;

                SetCellValueAndAlignment(worksheet, row, headerColumns["STT"], sttValue, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns["Đơn vị thực hiện"], getName(entity), isBold, ExcelHorizontalAlignment.Left);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"Năm {filter.ComparisonYear}"], entity.SLACompYear, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"01/{filter.ReportYear}"], $"{entity.SLAMonths[1]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"02/{filter.ReportYear}"], $"{entity.SLAMonths[2]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"03/{filter.ReportYear}"], $"{entity.SLAMonths[3]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"04/{filter.ReportYear}"], $"{entity.SLAMonths[4]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"05/{filter.ReportYear}"], $"{entity.SLAMonths[5]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"06/{filter.ReportYear}"], $"{entity.SLAMonths[6]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"07/{filter.ReportYear}"], $"{entity.SLAMonths[7]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"08/{filter.ReportYear}"], $"{entity.SLAMonths[8]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"09/{filter.ReportYear}"], $"{entity.SLAMonths[9]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"10/{filter.ReportYear}"], $"{entity.SLAMonths[10]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"11/{filter.ReportYear}"], $"{entity.SLAMonths[11]}%", isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[$"12/{filter.ReportYear}"], $"{entity.SLAMonths[12]}%", isBold);

                row++;
            }
            return row;
        }

        #endregion
    }
}

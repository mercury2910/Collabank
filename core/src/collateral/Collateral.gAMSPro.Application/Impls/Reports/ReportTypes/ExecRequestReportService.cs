using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.CoreModule.Utils;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Reports.Dto;
using Collateral.gAMSPro.RequestTypes;
using Collateral.gAMSPro.Status;
using GSOFTcore.gAMSPro.Dto;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using static Collateral.gAMSPro.Consts.ReportConsts;

namespace Collateral.gAMSPro.Reports
{
    public class ExecRequestReportService : gAMSProCollateralAppServiceBase, IExecRequestReportService
    {

        private readonly IRequestTypeService _requestTypeService;
        private readonly IStatusService _statusService;
        private const int StartRow = 3;

        public ExecRequestReportService(IRequestTypeService requestTypeService, IStatusService statusService)
        {
            _requestTypeService = requestTypeService;
            _statusService = statusService;
        }

        #region Public method
        public async Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter)
        {
            var employeeData = await GetDataAfterEmployee(filter);
            var clusterData = await GetDataAfterCluster(filter);
            var unitData = await GetDataAfterExecUnit(filter);

            var statusName = "Tất cả";
            if(filter.StatusId != null)
            {
                var status = await _statusService.GetStatusById(filter.StatusId.Value);
                statusName = status.StatusName;
            }

            var headers = await GetHeaders();
            var subHeaders = SUBHEADERS;

            return CreateExcelPackage(
                $"BAO_CAO_TQTHTH_{Guid.NewGuid()}.xlsx",
                excelPackage =>
                {
                    var worksheet = excelPackage.Workbook.Worksheets.Add("Workflow");
                    worksheet.OutLineApplyStyle = true;

                    CreateHeaders(worksheet, headers, subHeaders);
                    InsertData(filter.ReportType, worksheet, headers, subHeaders, clusterData, unitData, employeeData);

                    ApplyBorderToCells(worksheet);
                    worksheet.Cells.AutoFitColumns();

                    int totalColumns = headers.Count * headers[headers.Keys.First()].Count + subHeaders.Count;

                    InsertTitle(worksheet, totalColumns);
                    InsertSubtitle(worksheet, filter, totalColumns);
                    InsertStatus(worksheet, filter, totalColumns, statusName);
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

            titleCell.Value = "BÁO CÁO TÌNH HÌNH THỰC HIỆN YÊU CẦU CÁC CỤM TSBĐ";

            var titleRange = worksheet.Cells[$"A1:{(char)('A' + totalColumns - 1)}1"];
            titleRange.Merge = true;

            titleRange.Style.Font.Bold = true;
            titleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            titleRange.Style.Font.Size = 16;
        }

        private void InsertSubtitle(ExcelWorksheet worksheet, ReportExecRequestFilter filter, int totalColumns)
        {
            worksheet.InsertRow(2, 1);
            var subtitleCell = worksheet.Cells["A2"];

            subtitleCell.Value = $"Từ ngày {filter.ExecTimeMin} đến ngày {filter.ExecTimeMax}";

            var subtitleRange = worksheet.Cells[$"A2:{(char)('A' + totalColumns - 1)}2"];
            subtitleRange.Merge = true;

            subtitleRange.Style.Font.Bold = true;
            subtitleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            subtitleRange.Style.Font.Size = 12;
        }

        private void InsertStatus(ExcelWorksheet worksheet, ReportExecRequestFilter filter, int totalColumns, string statusName = "Tất cả")
        {
            worksheet.InsertRow(3, 1);

            var statusCell = worksheet.Cells["A3"];
            statusCell.Value = $"Trạng thái yêu cầu: ------{statusName}-----";

            var statusRange = worksheet.Cells[$"A3:{(char)('A' + totalColumns - 1)}3"];
            statusRange.Merge = true;

            statusRange.Style.Font.Bold = true;
            statusRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            statusRange.Style.Font.Size = 12;

            worksheet.InsertRow(4, 1);
        }

        private async Task<Dictionary<string, List<string>>> GetHeaders()
        {
            var execArea = ExecAreaConstsHelper.GetConstantsFromExecAreaConsts();
            var requestTypes = await _requestTypeService.GetRequestTypeNameList();
            return execArea.ToDictionary(area => area, area => requestTypes);
        }

        private void CreateHeaders(ExcelWorksheet worksheet, Dictionary<string, List<string>> headers, List<string> subHeaders)
        {
            int currentColumn = 1;
            foreach (var subHeader in subHeaders)
            {
                var cell = worksheet.Cells[1, currentColumn, 2, currentColumn];
                cell.Value = subHeader;
                cell.Merge = true;
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Font.Bold = true;
                currentColumn++;
            }

            foreach (var header in headers)
            {
                int subHeaderCount = header.Value.Count;
                var headerCell = worksheet.Cells[1, currentColumn, 1, currentColumn + subHeaderCount - 1];
                headerCell.Value = header.Key;
                headerCell.Merge = true;
                headerCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                headerCell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                headerCell.Style.Font.Bold = true;

                for (int i = 0; i < subHeaderCount; i++)
                {
                    var subHeaderCell = worksheet.Cells[2, currentColumn + i];
                    subHeaderCell.Value = header.Value[i];
                    subHeaderCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    subHeaderCell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    subHeaderCell.Style.Font.Bold = true;
                }
                currentColumn += subHeaderCount;
            }
        }

        private async Task<List<ClusterReport>> GetDataAfterCluster(ReportExecRequestFilter filter)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(filter) };
            var requests = await storeProcedureProvider
                .GetDataFromStoredProcedure<ExecRequestDto>(collateralStoreProcedureConsts.TSDB_REPORT_ExecRequestCluster, parameter);

            return GetGroupedData(requests, x => x.ClusterName, (key, group) => new ClusterReport
            {
                ClusterName = key,
                TotalCount = group.Count(),
                ReqTypeNums = GetReqTypeNums(group)
            });
        }

        private async Task<List<ExecUnitReport>> GetDataAfterExecUnit(ReportExecRequestFilter filter)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(filter) };
            var requests = await storeProcedureProvider
                .GetDataFromStoredProcedure<ExecRequestDto>(collateralStoreProcedureConsts.TSDB_REPORT_ExecRequestUnit, parameter);

            return GetGroupedData(requests, x => x.ExecUnitName, (key, group) => new ExecUnitReport
            {
                ExecUnitName = key,
                ClusterName = group.FirstOrDefault().ClusterName,
                TotalCount = group.Count(),
                ReqTypeNums = GetReqTypeNums(group)
            });
        }

        private async Task<List<EmployeeReport>> GetDataAfterEmployee(ReportExecRequestFilter filter)
        {
            var parameter = new JsonDto { Json = JsonSerializer.Serialize(filter) };
            var requests = await storeProcedureProvider
                .GetDataFromStoredProcedure<ExecRequestDto>(collateralStoreProcedureConsts.TSDB_REPORT_ExecRequestEmp, parameter);

            return GetGroupedData(requests, x => x.ExecEmployeeName, (key, group) => new EmployeeReport
            {
                ExecEmployeeName = key,
                ClusterName = group.FirstOrDefault().ClusterName,
                TotalCount = group.Count(),
                ReqTypeNums = GetReqTypeNums(group)
            });
        }

        private void InsertData(
            ExecRequestReportType reportType,
            ExcelWorksheet worksheet,
            Dictionary<string, List<string>> headers,
            List<string> subHeaders,
            List<ClusterReport> clusterData,
            List<ExecUnitReport> unitData,
            List<EmployeeReport> employeeData
        )
        {
            int row = StartRow;  // Assuming data starts from row 3

            // Insert data for each cluster
            for (int stt = 1; stt <= clusterData.Count(); stt++)
            {
                switch (reportType)
                {
                    case ExecRequestReportType.Cluster:
                        row = InsertDataAfterEntity(worksheet, clusterData, headers, subHeaders, row, clusterData[stt - 1].ClusterName, d => d.ClusterName, true);
                        break;
                    case ExecRequestReportType.ExecUnit:
                        row = InsertDataAfterEntity(worksheet, clusterData, headers, subHeaders, row, clusterData[stt - 1].ClusterName, d => d.ClusterName, true, true);
                        row = InsertDataAfterEntity(worksheet, unitData, headers, subHeaders, row, clusterData[stt - 1].ClusterName, d => d.ExecUnitName);
                        break;
                    case ExecRequestReportType.ExecEmployee:
                        row = InsertDataAfterEntity(worksheet, clusterData, headers, subHeaders, row, clusterData[stt - 1].ClusterName, d => d.ClusterName, true, true);
                        row = InsertDataAfterEntity(worksheet, employeeData, headers, subHeaders, row, clusterData[stt - 1].ClusterName, d => d.ExecEmployeeName);
                        break;
                }
            }

            AddTotalCountRow(worksheet, headers, subHeaders, row);
        }
        #endregion

        #region Ulti Function
        private List<T> GetGroupedData<T>(List<ExecRequestDto> requests, Func<ExecRequestDto, string> keySelector, Func<string, IGrouping<string, ExecRequestDto>, T> createReportItem)
        {
            return requests.GroupBy(keySelector).Select(group => createReportItem(group.Key, group)).ToList();
        }

        private Dictionary<Tuple<string, string>, int> GetReqTypeNums(IEnumerable<ExecRequestDto> requests)
        {
            return requests.GroupBy(x => new Tuple<string, string>(x.ExecArea, x.ReqTypeName)).ToDictionary(group => group.Key, group => group.Count());
        }

        private Dictionary<string, int> InitializeHeaderColumns(List<string> subHeaders, Dictionary<string, List<string>> headers)
        {
            Dictionary<string, int> headerColumns = new Dictionary<string, int>();

            // Initialize the column positions for subheaders
            for (int i = 0; i < subHeaders.Count; i++)
            {
                headerColumns[subHeaders[i]] = i + 1;  // +1 because Excel columns are 1-indexed
            }

            // Initialize the column positions for main headers
            int currentColumn = subHeaders.Count + 1;
            foreach (var execArea in headers.Keys)
            {
                headerColumns[execArea] = currentColumn;
                currentColumn += headers[execArea].Count;
            }

            return headerColumns;
        }

        private Dictionary<Tuple<string, string>, int> InitializeRequestTypeColumns(Dictionary<string, List<string>> headers, Dictionary<string, int> headerColumns)
        {
            Dictionary<Tuple<string, string>, int> requestTypeColumns = new Dictionary<Tuple<string, string>, int>();

            foreach (var execArea in headers.Keys)
            {
                for (int i = 0; i < headers[execArea].Count; i++)
                {
                    var key = new Tuple<string, string>(execArea, headers[execArea][i]);
                    requestTypeColumns[key] = headerColumns[execArea] + i;
                }
            }

            return requestTypeColumns;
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
            Dictionary<string, List<string>> headers,
            List<string> subHeaders,
            int row,
            string clusterName,
            Func<T, string> getName,
            bool convertSttToRoman = false,
            bool isBold = false
        ) where T : ClusterReport
        {
            var entitiesInCurrentCluster = entities.Where(e => e.ClusterName == clusterName).ToList();

            for (int stt = 1; stt <= entitiesInCurrentCluster.Count(); stt++)
            {
                var entity = entitiesInCurrentCluster[stt - 1];
                dynamic sttValue = convertSttToRoman ? UtilsFunctions.IntToRoman(stt) : stt;
                row = InsertCommonData(worksheet, headers, subHeaders, row, sttValue, entity, getName(entity),isBold);
            }
            return row;
        }

        private int InsertCommonData(
            ExcelWorksheet worksheet,
            Dictionary<string, List<string>> headers,
            List<string> subHeaders,
            int row,
            dynamic stt,
            dynamic data,
            string clusterName,
            bool isBold = false
        )
        {
            var headerColumns = InitializeHeaderColumns(subHeaders, headers);
            var requestTypeColumns = InitializeRequestTypeColumns(headers, headerColumns);

            SetCellValueAndAlignment(worksheet, row, headerColumns["STT"], stt, isBold);
            SetCellValueAndAlignment(worksheet, row, headerColumns["Cụm TSĐB"], clusterName, isBold, ExcelHorizontalAlignment.Left);
            SetCellValueAndAlignment(worksheet, row, headerColumns["Tổng"], data.TotalCount, isBold);

            // Insert data for dynamic columns
            foreach (var execArea in headers.Keys)
            {
                foreach (var requestType in headers[execArea])
                {
                    var key = new Tuple<string, string>(execArea, requestType);
                    if (data.ReqTypeNums.TryGetValue(key, out int totalCount))
                    {
                        SetCellValueAndAlignment(worksheet, row, requestTypeColumns[key], totalCount, isBold);
                    }
                    else
                    {
                        SetCellValueAndAlignment(worksheet, row, requestTypeColumns[key], 0, isBold);
                    }
                }
            }

            return row + 1;  // Return the next row number
        }

        private void AddTotalCountRow(ExcelWorksheet worksheet, Dictionary<string, List<string>> headers, List<string> subHeaders, int row)
        {
            var headerColumns = InitializeHeaderColumns(subHeaders, headers);
            int currentColumn = headerColumns.Values.Max() + 1;

            // Add a new row for the total count
            worksheet.Cells[row, headerColumns["Cụm TSĐB"]].Value = "Tổng cộng";
            worksheet.Cells[row, headerColumns["Cụm TSĐB"]].Style.Font.Bold = true;
            worksheet.Cells[row, headerColumns["Cụm TSĐB"]].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // Calculate the sum for each column from "Tổng" onwards
            for (int col = headerColumns["Tổng"]; col <= currentColumn; col++)
            {
                // Insert the Excel formula for sum
                string formula = $"SUMIFS({worksheet.Cells[StartRow, col].Address}:{worksheet.Cells[row - 1, col].Address}, {worksheet.Cells[StartRow, headerColumns["STT"]].Address}:{worksheet.Cells[row - 1, headerColumns["STT"]].Address}, \"*\"&\"*\")";
                worksheet.Cells[row, col].Formula = formula;
                worksheet.Cells[row, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[row, col].Style.Font.Bold = true;
            }

            // Update the formulas in the worksheet
            worksheet.Calculate();
        }
        #endregion
    }
}

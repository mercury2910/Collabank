using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.CoreModule.Utils;
using Collateral.gAMSPro.Reports.Dto;
using Collateral.gAMSPro.RequestTypes;
using GSOFTcore.gAMSPro.Dto;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Collateral.gAMSPro.Consts.ReportConsts;

namespace Collateral.gAMSPro.Reports
{
    public class ProductivityProportionReportService : gAMSProCollateralAppServiceBase, IProductivityProportionReportService
    {

        private readonly IRequestTypeService _requestTypeService;
        private const int StartRow = 2;

        public ProductivityProportionReportService(IRequestTypeService requestTypeService)
        {
            _requestTypeService = requestTypeService;
        }

        #region Public method
        public async Task<FileDto> GetProductivityProportionReport(ReportProductivityProportionFilter filter)
        {
            var headers = GetHeaders(filter);
            var employeeData = await GetDataAfterEmployee(filter);
            var clusterData = await GetDataAfterCluster(filter);

            return CreateExcelPackage(
                $"BAO_CAO_NANG_SUAT_LAO_DONG_THEO_TI_TRONG_{Guid.NewGuid()}.xlsx",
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

            titleCell.Value = "BÁO CÁO CHI TIẾT NĂNG SUẤT LAO ĐỘNG";

            var titleRange = worksheet.Cells[$"A1:{(char)('A' + totalColumns - 1)}1"];
            titleRange.Merge = true;

            titleRange.Style.Font.Bold = true;
            titleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            titleRange.Style.Font.Size = 16;
        }

        private void InsertSubtitle(ExcelWorksheet worksheet, ReportProductivityProportionFilter filter, int totalColumns)
        {
            worksheet.InsertRow(2, 1);
            var subtitleCell = worksheet.Cells["A2"];

            subtitleCell.Value = $"Tháng {filter.ReportMonth} năm {filter.ReportYear}";

            var subtitleRange = worksheet.Cells[$"A2:{(char)('A' + totalColumns - 1)}2"];
            subtitleRange.Merge = true;

            subtitleRange.Style.Font.Bold = true;
            subtitleRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            subtitleRange.Style.Font.Size = 12;

            worksheet.InsertRow(3, 1);
        }

        private List<string> GetHeaders(ReportProductivityProportionFilter filter)
        {
            var subHeaders = SUBHEADERS;
            subHeaders.Remove("Tổng");

            var monthPrev = filter.ReportMonth == 1 ? 12 : filter.ReportMonth - 1;
            var reportYearPrev = filter.ReportMonth == 1 ? filter.ReportYear - 1 : filter.ReportYear;

            var reportYear = $"Số lượng yêu cầu {filter.ComparisonYear}";
            var reportMonthComparation = $"Số lượng yêu cầu {filter.ReportMonth}/{filter.ComparisonYear}";
            var reportMonthPrevious = $"Số lượng yêu cầu {monthPrev}/{reportYearPrev}";
            var reportMonth = $"Số lượng yêu cầu {filter.ReportMonth}/{filter.ReportYear}";
            var proportionMonth = $"Tỷ lệ NSLĐ BQ tháng {filter.ReportMonth}/{filter.ReportYear} so với {filter.ReportMonth}/{filter.ComparisonYear}";
            var proportionMonthPrevious = $"Tỷ lệ NSLĐ BQ tháng {filter.ReportMonth}/{filter.ReportYear} so với {monthPrev}/{reportYearPrev}";

            var headers = new List<string>();
            headers.AddRange(subHeaders);
            headers.Add(reportYear);
            headers.Add(reportMonthComparation);
            headers.Add(reportMonthPrevious);
            headers.Add(reportMonth);
            headers.Add(proportionMonth);
            headers.Add(proportionMonthPrevious);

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


        private async Task<List<ProdPropClusterReport>> GetDataAfterCluster(ReportProductivityProportionFilter filter)
        {
            var requests = await storeProcedureProvider
                .GetDataFromStoredProcedure<ProdPropClusterReport>(collateralStoreProcedureConsts.TSDB_REPORT_ProdPropCluster, filter);
            return requests;
        }

        private async Task<List<ProdPropEmpReport>> GetDataAfterEmployee(ReportProductivityProportionFilter filter)
        {
            var requests = await storeProcedureProvider
                .GetDataFromStoredProcedure<ProdPropEmpReport>(collateralStoreProcedureConsts.TSDB_REPORT_ProdPropEmpReport, filter);
            return requests;
        }

        private void InsertData(
            ExcelWorksheet worksheet,
            List<string> headers,
            ReportProductivityProportionFilter filter,
            List<ProdPropClusterReport> clusterData,
            List<ProdPropEmpReport> employeeData
        )
        {
            int row = StartRow;  // Assuming data starts from row 3

            // Insert data for each cluster
            for (int stt = 1; stt <= clusterData.Count(); stt++)
            {
                row = InsertDataAfterEntity(worksheet, clusterData, headers, filter, row, clusterData[stt - 1].ClusterName, d => d.ClusterName, true, true);
                row = InsertDataAfterEntity(worksheet, employeeData, headers, filter, row, clusterData[stt - 1].ClusterName, d => d.ExecEmpName);
            }

            AddTotalCountRow(worksheet, headers, StartRow, row);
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
            ReportProductivityProportionFilter filter,
            int row,
            string clusterName,
            Func<T, string> getName,
            bool convertSttToRoman = false,
            bool isBold = false
        ) where T : ProdPropReport
        {
            var reportYear = $"Số lượng yêu cầu {filter.ComparisonYear}";
            var reportMonthComparation = $"Số lượng yêu cầu {filter.ReportMonth}/{filter.ComparisonYear}";
            var reportMonthPrevious = filter.ReportMonth == 1 ?
                $"Số lượng yêu cầu 12/{filter.ReportYear - 1}" :
                $"Số lượng yêu cầu {filter.ReportMonth - 1}/{filter.ReportYear}";
            var reportMonth = $"Số lượng yêu cầu {filter.ReportMonth}/{filter.ReportYear}";


            var entitiesInCurrentCluster = entities.Where(e => e.ClusterName == clusterName).ToList();
            var headerColumns = InitializeHeaderColumns(headers);

            for (int stt = 1; stt <= entitiesInCurrentCluster.Count(); stt++)
            {
                var entity = entitiesInCurrentCluster[stt - 1];
                dynamic sttValue = convertSttToRoman ? UtilsFunctions.IntToRoman(stt) : stt;

                SetCellValueAndAlignment(worksheet, row, headerColumns["STT"], sttValue, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns["Cụm TSĐB"], getName(entity), isBold, ExcelHorizontalAlignment.Left);
                SetCellValueAndAlignment(worksheet, row, headerColumns[reportYear], entity.TotalCountCompYear, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[reportMonthComparation], entity.TotalCountReportMonthComp, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[reportMonthPrevious], entity.TotalCountReportMonthPrev, isBold);
                SetCellValueAndAlignment(worksheet, row, headerColumns[reportMonth], entity.TotalCountReportMonth, isBold);

                row++;
            }
            return row;
        }

        private void AddTotalCountRow(ExcelWorksheet worksheet, List<string> headers, int startRow = 3, int endRow = 10)
        {
            var headerColumns = InitializeHeaderColumns(headers);
            int currentColumn = headerColumns.Values.Max();

            // Assign value for each row of data
            for (int row = startRow; row < endRow; row++)
            {
                // Assign value for the penultimate column = column 6 / column 4 (percentage rounded to integer)
                string formulaPenultimate = $"IF({worksheet.Cells[row, 4].Address}=0, IF({worksheet.Cells[row, 6].Address}=0, \"0%\", \"100%\"), TEXT(ROUND({worksheet.Cells[row, 6].Address}/{worksheet.Cells[row, 4].Address}*100, 0), \"0%\"))";
                worksheet.Cells[row, currentColumn - 1].Formula = formulaPenultimate;
                worksheet.Cells[row, currentColumn - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[row, currentColumn - 1].Style.Font.Bold = true;

                // Assign value for the last column = column 6 / column 5 (percentage rounded to integer)
                string formulaLast = $"IF({worksheet.Cells[row, 5].Address}=0, IF({worksheet.Cells[row, 6].Address}=0, \"0%\", \"100%\"), TEXT(ROUND({worksheet.Cells[row, 6].Address}/{worksheet.Cells[row, 5].Address}*100, 0), \"0%\"))";
                worksheet.Cells[row, currentColumn].Formula = formulaLast;
                worksheet.Cells[row, currentColumn].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[row, currentColumn].Style.Font.Bold = true;
            }

            // Add a row after endRow to calculate the sum and percentage
            int totalRow = endRow;
            for (int col = 3; col <= 6; col++)
            {
                // Insert the Excel formula for sum with condition that STT is a string
                string formula = $"SUMIFS({worksheet.Cells[startRow, col].Address}:{worksheet.Cells[endRow, col].Address}, {worksheet.Cells[startRow, headerColumns["STT"]].Address}:{worksheet.Cells[endRow, headerColumns["STT"]].Address}, \"*\"&\"*\")";
                worksheet.Cells[totalRow, col].Formula = formula;
                worksheet.Cells[totalRow, col].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells[totalRow, col].Style.Font.Bold = true;
            }

            // Calculate percentage for the penultimate and last column with the updated totalRow
            string formulaPenultimateTotal = $"IF({worksheet.Cells[totalRow, 4].Address}=0, IF({worksheet.Cells[totalRow, 6].Address}=0, \"0%\", \"100%\"), TEXT(ROUND({worksheet.Cells[totalRow, 6].Address}/{worksheet.Cells[totalRow, 4].Address}*100, 0), \"0%\"))";
            worksheet.Cells[totalRow, currentColumn - 1].Formula = formulaPenultimateTotal;
            worksheet.Cells[totalRow, currentColumn - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[totalRow, currentColumn - 1].Style.Font.Bold = true;

            string formulaLastTotal = $"IF({worksheet.Cells[totalRow, 5].Address}=0, IF({worksheet.Cells[totalRow, 6].Address}=0, \"0%\", \"100%\"), TEXT(ROUND({worksheet.Cells[totalRow, 6].Address}/{worksheet.Cells[totalRow, 5].Address}*100, 0), \"0%\"))";
            worksheet.Cells[totalRow, currentColumn].Formula = formulaLastTotal;
            worksheet.Cells[totalRow, currentColumn].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[totalRow, currentColumn].Style.Font.Bold = true;
        }

        #endregion
    }
}

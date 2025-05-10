using Aspose.Cells;
using Aspose.Words;
using Aspose.Words.MailMerging;
using Common.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using GSOFTcore.gAMSPro.Report.Dto;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FileTypeConst = GSOFTcore.gAMSPro.Report.Dto.FileTypeConst;
using ReportInfo = GSOFTcore.gAMSPro.Report.Dto.ReportInfo;

namespace GSOFTcore.gAMSPro.Report
{
    public class ReportExporter : IReportExporter
    {
        private readonly string directionReport;

        private readonly IStoreProcedureProvider _storeProcedureProvider;
        private readonly IConfigurationRoot appConfiguration;

        public ReportExporter(IStoreProcedureProvider storeProc, IHostingEnvironment env)
        {
            this._storeProcedureProvider = storeProc;
            this.appConfiguration = env.GetAppConfiguration();
            directionReport = env.ContentRootPath + this.appConfiguration["App:ReportDirectory"];

        }


        private async Task<DataSet> GetDataFromStoreToReport(string storeName, List<ReportParameter> parameters)
        {
            try
            {
                DataSet data = await _storeProcedureProvider.GetMultiDataFromStoredProcedure(storeName, parameters);
                for (int i = 0; i < data.Tables.Count; i++)
                {
                    data.Tables[i].TableName = "table" + i;
                }

                //data.Relations.Add(new DataRelation("CustomerType", data.Tables[0].Columns["Id"], data.Tables[1].Columns["CustomerTypeCode"], false));

                return data;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<WorkbookDesigner> CreateExcelFileAndDesign(ReportInfo info)
        {
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            //data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns["Id"], data.Tables[0].Columns["CustomerTypeCode"], true));
            Workbook designer = new Workbook(directionReport + info.PathName);
            
            int TableCount = data.Tables.Count;
            
            WorkbookDesigner designWord = new WorkbookDesigner(designer);

            foreach (var item in info.Values)
            {
                designWord.SetDataSource(item.Name, item.Value);
            }

            for (int i = 0; i < TableCount; i++)
            {
                int rows = data.Tables[i].Rows.Count;
                int cols = data.Tables[i].Columns.Count;

                
                for (int row = 0; row < rows; row++)
                    for (int col = 0; col < cols; col++)
                    {
                        var obj = data.Tables[i].Rows[row][col];
                        if (obj.GetType() == typeof(string))
                        {
                            string _value = obj.ToString();
                            bool check = _value.StartsWith('=') ||
                                    _value.StartsWith('+') ||
                                    _value.StartsWith('-') ||
                                    _value.StartsWith('@');

                            if (check)
                            {
                                data.Tables[i].Rows[row][col] = _value.Insert(0, "'");
                            }
                        }
                    }
                
            }

            designWord.SetDataSource(data);
            designWord.Process(false);
            designWord.Workbook.FileName = info.PathName;
            designWord.Workbook.FileFormat = FileFormatType.Xlsx;
            designWord.Workbook.Settings.CalcMode = CalcModeType.Automatic;
            designWord.Workbook.Settings.RecalculateBeforeSave = true;
            designWord.Workbook.Settings.ReCalculateOnOpen = true;
            designWord.Workbook.Settings.CheckCustomNumberFormat = true;

            return designWord;
        }

        public async Task<WorkbookDesigner> CreateExcelFileMultiSheetAndDesign(ReportInfo info)
        {
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            //data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns["Id"], data.Tables[0].Columns["CustomerTypeCode"], true));
            Workbook designer = new Workbook(directionReport + info.PathName);


            int TableCount = data.Tables.Count;

            WorkbookDesigner designWord = new WorkbookDesigner(designer);


            foreach (var item in info.Values)
            {
                designWord.SetDataSource(item.Name, item.Value);
            }

            //temp lưu giá trị branch
            string branch_temp = "";
            int index_sheet_temp = 0;
            int row_temp = 0;
            int stt_temp = 1;
            for (int i = 0; i < TableCount; i++)
            {
                int rows = data.Tables[i].Rows.Count;
                int cols = data.Tables[i].Columns.Count;


                for (int row = 0; row < rows; row++)
                {
                    if (i == 0)
                    {
                        // check branch co thay doi khong
                        if (branch_temp != data.Tables[0].Rows[row][16].ToString())
                        {
                            stt_temp = 1;
                            branch_temp = (string)data.Tables[0].Rows[row][16];

                            // add a new worksheet to the Excel object
                            int sheetIndex = designer.Worksheets.Add();
                            index_sheet_temp = sheetIndex;
                            Worksheet worksheetcopy = designer.Worksheets[index_sheet_temp];
                            worksheetcopy.Copy(designer.Worksheets[0]);
                            worksheetcopy.Name = (string)data.Tables[0].Rows[row][18];
                            worksheetcopy.Cells["A6"].PutValue("Đơn vị/Phòng/Bộ phận nhận: "
                                + (string)data.Tables[0].Rows[row][18]);
                            worksheetcopy.Cells["E9"].PutValue(data.Tables[3].Rows[row_temp][1]);
                            row_temp++;
                        }
                        else { stt_temp++; }

                        // Lấy worksheet mới tạo
                        Worksheet worksheet = designer.Worksheets[index_sheet_temp];

                        //worksheet.Cells.DeleteRange(8, 0, 8, 10, ShiftType.Up);
                        if (stt_temp == 1)
                        {
                            worksheet.Cells.InsertRow(8);
                            worksheet.Cells["A9"].PutValue(stt_temp);
                            worksheet.Cells["B9"].PutValue(data.Tables[0].Rows[row][5]);
                            worksheet.Cells["C9"].PutValue(data.Tables[0].Rows[row][6]);
                            worksheet.Cells["D9"].PutValue(data.Tables[0].Rows[row][12]);
                            worksheet.Cells["E9"].PutValue(data.Tables[0].Rows[row][9]);
                            worksheet.Cells["F9"].PutValue(data.Tables[0].Rows[row][19]);
                            //worksheet.Cells["G9"].PutValue(data.Tables[0].Rows[row][9]);
                            worksheet.Cells["H9"].PutValue(data.Tables[0].Rows[row][10]);
                        }
                        else
                        {
                            string row_item = (8 + stt_temp).ToString();
                            worksheet.Cells.InsertRow(7 + stt_temp);
                            worksheet.Cells["A" + row_item].PutValue(stt_temp);
                            worksheet.Cells["B" + row_item].PutValue(data.Tables[0].Rows[row][5]);
                            worksheet.Cells["C" + row_item].PutValue(data.Tables[0].Rows[row][6]);
                            worksheet.Cells["D" + row_item].PutValue(data.Tables[0].Rows[row][12]);
                            worksheet.Cells["E" + row_item].PutValue(data.Tables[0].Rows[row][9]);
                            worksheet.Cells["F" + row_item].PutValue(data.Tables[0].Rows[row][19]);
                            //worksheet.Cells["G10"].PutValue(data.Tables[0].Rows[row][9]);
                            worksheet.Cells["H" + row_item].PutValue(data.Tables[0].Rows[row][10]);
                        }

                    }


                    for (int col = 0; col < cols; col++)
                    {
                        var obj = data.Tables[i].Rows[row][col];
                        if (obj.GetType() == typeof(string))
                        {
                            string _value = obj.ToString();
                            bool check = _value.StartsWith('=') ||
                                    _value.StartsWith('+') ||
                                    _value.StartsWith('-') ||
                                    _value.StartsWith('@');

                            if (check)
                            {
                                data.Tables[i].Rows[row][col] = _value.Insert(0, "'");
                            }
                        }
                    }
                }
            }

            designWord.SetDataSource(data);


            designWord.Process(false);
            designWord.Workbook.FileName = info.PathName;
            designWord.Workbook.FileFormat = FileFormatType.Xlsx;
            designWord.Workbook.Settings.CalcMode = CalcModeType.Automatic;
            designWord.Workbook.Settings.RecalculateBeforeSave = true;
            designWord.Workbook.Settings.ReCalculateOnOpen = true;
            designWord.Workbook.Settings.CheckCustomNumberFormat = true;






            return designWord;
        }

        private async Task<MemoryStream> CreateExcelFile(ReportInfo info)
        {
            var designWord = await CreateExcelFileAndDesign(info);

            if (info.ProcessMerge == true)
            {
                ProcessMergeCell(designWord.Workbook);
            }

            MemoryStream str = new MemoryStream();
            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Pdf);
                    //doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
                    break;
                case FileTypeConst.Excel:
                    designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
                    //doc.Save(stream, Aspose.Words.SaveFormat.Excel);
                    break;
            }
            return str;

        }

        private async Task<MemoryStream> CreateExcelFileMultiSheet(ReportInfo info)
        {
            var designWord = await CreateExcelFileMultiSheetAndDesign(info);

            if (info.ProcessMerge == true)
            {
                ProcessMergeCell(designWord.Workbook);
            }

            MemoryStream str = new MemoryStream();
            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Pdf);
                    //doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
                    break;
                case FileTypeConst.Excel:
                    designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
                    //doc.Save(stream, Aspose.Words.SaveFormat.Excel);
                    break;
            }
            return str;

        }

        void ProcessMergeCell(Workbook wb)
        {
            string startMergeMarkup = "StartMerge.";
            string endMergeMarkup = "EndMerge.";
            string textMerge = "";
            foreach (var ws in wb.Worksheets)
            {
                int rowBegin, rowEnd, colBegin, colEnd;
                if (ws.Cells.FirstCell == null)
                {
                    continue;
                }
                rowBegin = ws.Cells.FirstCell.Row;
                rowEnd = ws.Cells.LastCell.Row;
                colBegin = ws.Cells.FirstCell.Column;
                colEnd = ws.Cells.MaxColumn;

                var CellSStyle = ws.Cells["A"].GetStyle();
                //CellSStyle.
                //ws.Cells["A"].SetStyle()

                for (int rowIndex = rowBegin; rowIndex <= rowEnd; rowIndex++)
                {
                    int colStartMerge = -1, colEndMerge = -1;
                    for (int colIndex = colBegin; colIndex <= colEnd; colIndex++)
                    {
                        var cell = ws.Cells.Rows[rowIndex][colIndex];
                        if (cell.Value != null && cell.Value.ToString().StartsWith(startMergeMarkup))
                        {
                            colStartMerge = colIndex;
                            cell.Value = cell.Value.ToString().Substring(startMergeMarkup.Length);
                            textMerge = cell.Value.ToString();
                        }

                        if (cell.Value != null && cell.Value.ToString().StartsWith(endMergeMarkup) && colStartMerge >= 0)
                        {
                            colEndMerge = colIndex;
                            cell.Value = cell.Value.ToString().Substring(endMergeMarkup.Length);
                            textMerge += cell.Value;
                            var style = ws.Cells.Rows[rowIndex][colStartMerge].GetStyle();
                            ws.Cells.Merge(rowIndex, colStartMerge, 1, colEndMerge - colStartMerge + 1);

                            ws.Cells.Rows[rowIndex][colStartMerge].Value = textMerge;
                            style.HorizontalAlignment = TextAlignmentType.Left;
                            ws.Cells.Rows[rowIndex][colStartMerge].SetStyle(style);
                            textMerge = "";
                        }
                    }
                }
            }
        }

        private async Task<MemoryStream> CreateWordFile(ReportInfo info)
        {
            CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            //data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns["Id"], data.Tables[0].Columns["CustomerTypeCode"], true));

            Document doc = new Document(directionReport + info.PathName);


            doc.MailMerge.CleanupParagraphsWithPunctuationMarks = true;
            doc.MailMerge.CleanupOptions = MailMergeCleanupOptions.RemoveUnusedFields | MailMergeCleanupOptions.RemoveUnusedRegions;

            doc.MailMerge.Execute(info.Values.Select(x => x.Name).ToArray(), info.Values.Select(x => x.Value).ToArray());


            doc.MailMerge.ExecuteWithRegions(data);


            MemoryStream stream = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
                    break;
                case FileTypeConst.Word:
                    doc.Save(stream, Aspose.Words.SaveFormat.Docx);
                    break;
            }


            return stream;

        }

        public async Task<MemoryStream> GetReportFile(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFile(info);
                    break;
                case FileTypeConst.Pdf:
                    if (info.PathName.Split('.')[info.PathName.Split('.').Length - 1] == "xlsx")
                    {
                        str = await CreateExcelFile(info);
                    }
                    else
                    {
                        str = await CreateWordFile(info);
                    }
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }




            return str;
        }

        public async Task<MemoryStream> GetReportFileMultiSheet(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFileMultiSheet(info);
                    break;
                case FileTypeConst.Pdf:
                    if (info.PathName.Split('.')[info.PathName.Split('.').Length - 1] == "xlsx")
                    {
                        str = await CreateExcelFileMultiSheet(info);
                    }
                    else
                    {
                        str = await CreateWordFile(info);
                    }
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }
            return str;
        }
        public MemoryStream GetReportFileFromHtml(ReportHtmlInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {

                case FileTypeConst.Pdf:
                    str = CreateWordFileFromHtml(info);
                    break;
                case FileTypeConst.Word:
                    str = CreateWordFileFromHtml(info);
                    break;
            }




            return str;
        }
        private MemoryStream CreateWordFileFromHtml(ReportHtmlInfo info)
        {




            Document doc = new Document();
            //switch (info.PageSize)
            //{
            //    case "A3":
            //        foreach (Section section in doc.Sections)
            //        {
            //            section.PageSetup.PaperSize = Aspose.Words.PaperSize.A3;
            //        }
            //        break;
            //    case "A4":
            //        foreach (Section section in doc.Sections)
            //        {
            //            section.PageSetup.PaperSize = Aspose.Words.PaperSize.A4;
            //        }
            //        break;
            //}


            DocumentBuilder builder = new DocumentBuilder(doc);

            builder.InsertHtml(info.HTMLString);

            doc.UpdatePageLayout();


            MemoryStream stream = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
                    break;
                case FileTypeConst.Word:
                    doc.Save(stream, Aspose.Words.SaveFormat.Docx);
                    break;
                
            }

            return stream;

        }

        //truongnv
        public async Task<MemoryStream> GetReportFileCustomFomart(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFileCustomFomart(info);
                    break;
                case FileTypeConst.Pdf:
                    str = await CreateWordFile(info);
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }




            return str;
        }
        //truongnv
        public async Task<MemoryStream> GetReportFile_BCKH_CustomFomart(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFile_BCKH_CustomFomart(info);
                    break;
                case FileTypeConst.Pdf:
                    str = await CreateWordFile(info);
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }
            return str;
        }
        //truongnv
        private async Task<MemoryStream> CreateExcelFile_BCKH_CustomFomart(ReportInfo info)
        {
            var designWord = await CreateExcelFileAndDesign(info);
            Custom_BCKH_Fomart(designWord.Workbook);
            MemoryStream str = new MemoryStream();
            designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
            return str;
        }
        //truopngnv
        private async Task<MemoryStream> CreateExcelFileCustomFomart(ReportInfo info)
        {
            var designWord = await CreateExcelFileAndDesign(info);


            CustomFomart(designWord.Workbook);


            MemoryStream str = new MemoryStream();
            designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);

            return str;

        }
        //truongnv
        void CustomFomart(Workbook wb)
        {
            string startMergeMarkup = "StartMerge.";
            string endMergeMarkup = "EndMerge.";
            string textMerge = "";
            foreach (var ws in wb.Worksheets)
            {

                int rowBegin, rowEnd, colBegin, colEnd;
                if (ws.Cells.FirstCell == null)
                {
                    continue;
                }
                rowBegin = ws.Cells.FirstCell.Row + 2;
                rowEnd = ws.Cells.LastCell.Row;
                colBegin = ws.Cells.FirstCell.Column;
                colEnd = ws.Cells.LastCell.Column;


                for (int rowIndex = rowBegin; rowIndex <= rowEnd; rowIndex++)
                {
                    int colStartMerge = -1, colEndMerge = -1;
                    var cell = ws.Cells.Rows[rowIndex][colBegin];
                    var style = cell.GetStyle();
                    if (cell.Value != null)
                    {
                        if (cell.Value.ToString().All(char.IsDigit))
                        {
                            style.HorizontalAlignment = TextAlignmentType.Center;
                            cell.SetStyle(style);
                        }
                        else if (cell.Value.ToString().Length <= 2)
                        {
                            style.HorizontalAlignment = TextAlignmentType.Left;
                            style.Font.IsBold = true;
                            cell.SetStyle(style);
                        }
                        else
                        {
                            style.HorizontalAlignment = TextAlignmentType.Right;

                            cell.SetStyle(style);

                        }
                    }
                }
            }

        }
        //truongnv
        void Custom_BCKH_Fomart(Workbook wb)
        {
            string startMergeMarkup = "StartMerge.";
            string endMergeMarkup = "EndMerge.";
            string textMerge = "";
            foreach (var ws in wb.Worksheets)
            {

                int rowBegin, rowEnd, colBegin, colEnd;
                if (ws.Cells.FirstCell == null)
                {
                    continue;
                }
                rowBegin = ws.Cells.FirstCell.Row + 7;
                rowEnd = ws.Cells.LastCell.Row;
                colBegin = ws.Cells.FirstCell.Column;
                colEnd = ws.Cells.LastCell.Column;

                string temp = "";

                //XỬ lý cột 'MỤC'
                for (int rowIndex = rowBegin; rowIndex <= rowEnd; rowIndex++)
                {
                    var cell = ws.Cells.Rows[rowIndex][colBegin];

                    var style = cell.GetStyle();
                    if (cell.Value != null)
                    {
                        //Merge
                        if (temp == cell.Value.ToString())
                        {
                            cell.Value = "";
                        }
                        else
                        {
                            temp = cell.Value.ToString();
                        }

                        style.IsTextWrapped = false;
                        //A, B, C,A1, A2...
                        if ((cell.Value.ToString().Length == 1) || (cell.Value.ToString().Length > 1 && !cell.Value.ToString().Contains('.')))
                        {
                            var rowCells = ws.Cells.Rows[rowIndex][colBegin];
                            style.HorizontalAlignment = TextAlignmentType.Left;
                            rowCells.SetStyle(style);
                        }

                        //A1.01, A2.01...
                        if (cell.Value.ToString().Contains('.'))
                        {
                            var rowCells = ws.Cells.Rows[rowIndex][colBegin];
                            style.HorizontalAlignment = TextAlignmentType.Right;
                            rowCells.SetStyle(style);
                        }
                    }
                }

                for (int rowIndex = rowBegin; rowIndex <= rowEnd; rowIndex++)
                {
                    var cell = ws.Cells.Rows[rowIndex][colBegin + 1];
                    if (cell.Value != null)
                    {
                        //Merge
                        if (temp == cell.Value.ToString())
                        {
                            cell.Value = "";
                        }
                        else
                        {
                            temp = cell.Value.ToString();
                        }
                    }
                    cell = ws.Cells.Rows[rowIndex][colBegin + 2];
                    if (cell.Value != null)
                    {
                        if (string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        {
                            cell.Value = null;
                        }
                    }
                    cell = ws.Cells.Rows[rowIndex][colBegin + 3];
                    if (cell.Value != null)
                    {
                        if (string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        {
                            cell.Value = null;
                        }
                    }
                }
            }
        }














        public async Task<dynamic> CreateExcelFileAndDesignDynamicColumn(ReportInfo info)
        {
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            //data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns["Id"], data.Tables[0].Columns["CustomerTypeCode"], true));
            Workbook designer = new Workbook(directionReport + info.PathName);


            WorkbookDesigner designWord = new WorkbookDesigner(designer);

            foreach (var item in info.Values)
            {
                designWord.SetDataSource(item.Name, item.Value);
            }

            int TableCount = data.Tables.Count;

            for (int i = 0; i < TableCount; i++)
            {
                int rows = data.Tables[i].Rows.Count;
                int cols = data.Tables[i].Columns.Count;

                for (int row = 0; row < rows; row++)
                    for (int col = 0; col < cols; col++)
                    {
                        var obj = data.Tables[i].Rows[row][col];
                        if (obj.GetType() == typeof(string))
                        {
                            string _value = obj.ToString();
                            bool check = _value.StartsWith('=') ||
                                    _value.StartsWith('+') ||
                                    _value.StartsWith('-') ||
                                    _value.StartsWith('@');

                            if (check)
                            {
                                data.Tables[i].Rows[row][col] = _value.Insert(0, "'");
                            }
                        }
                    }

            }
            designWord.SetDataSource(data);

            designWord.Process(false);
            designWord.Workbook.FileName = info.PathName;
            designWord.Workbook.FileFormat = FileFormatType.Xlsx;
            designWord.Workbook.Settings.CalcMode = CalcModeType.Automatic;
            designWord.Workbook.Settings.RecalculateBeforeSave = true;
            designWord.Workbook.Settings.ReCalculateOnOpen = true;
            designWord.Workbook.Settings.CheckCustomNumberFormat = true;




            return new
            {
                designWord = designWord,
                data = data
            };
        }
        void DynamicColumnFomart(Workbook wb, DataSet data)
        {
            var _dataSheetSource = data.Tables[0];
            var _dynamicSource = data.Tables[1];
            foreach (var ws in wb.Worksheets)
            {
                int rowBegin, rowEnd, colBegin, colEnd;
                if (ws.Cells.FirstCell == null)
                {
                    continue;
                }

                rowBegin = ws.Cells.FirstCell.Row;
                rowEnd = ws.Cells.LastCell.Row;
                colBegin = ws.Cells.FirstCell.Column;
                colEnd = ws.Cells.MaxColumn;

                int dynamicCollOffset = -1, dynamicRowOffset = -1;
                string dynamicColName = "";

                //Tìm vị trí chèn
                for (int i = rowBegin; i < rowEnd; i++)
                {
                    for (int j = colBegin; j < colEnd; j++)
                    {
                        if (ws.Cells.Rows[i][j].Value != null)
                        {
                            string regex = @"<dynamic>(.*)<\/dynamic>";
                            Match match = Regex.Match(ws.Cells.Rows[i][j].Value.ToString(), regex);
                            if (match.Success)
                            {
                                dynamicRowOffset = i;
                                dynamicCollOffset = j;
                                dynamicColName = match.Groups[1].Value;
                                goto findDynamicPositionDone;
                            }
                        }
                    }
                }

            findDynamicPositionDone:;

                if (dynamicCollOffset == -1 || dynamicRowOffset == -1)
                {
                    return;
                }

                //Tìm số lượng cột chèn thêm
                int maxDynamicCollCount = 0;
                int maxRowInDynamicSouce = _dynamicSource.Rows.Count;
                for (int i = 0; i < maxRowInDynamicSouce; i++)
                {
                    int x = 0;
                    maxDynamicCollCount = Int32.TryParse(_dynamicSource.Rows[i][2].ToString(), out x) && x > maxDynamicCollCount
                        ? x : maxDynamicCollCount;
                }

                //Chèn thêm cột dựa vào số lượng cột đã tìm được
                for (int i = 0; i < maxDynamicCollCount; i++)
                {
                    ws.Cells.InsertColumn(dynamicCollOffset + i, true);
                    ws.Cells.Rows[dynamicRowOffset][dynamicCollOffset + i].Value = dynamicColName + " " + (i + 1);
                }
                ws.Cells.DeleteColumn(dynamicCollOffset + maxDynamicCollCount);

                //Chèn giá trị vào hàng thuộc mấy cột mới thêm
                int stt = 0;
                for (int i = dynamicRowOffset + 1; i < rowEnd; i++)
                {
                    stt++;
                    int phase = 0;
                    for (int j = dynamicCollOffset; j < maxDynamicCollCount + dynamicCollOffset; j++)
                    {
                        phase++;
                        for (int k = 0; k < _dynamicSource.Rows.Count; k++)
                        {
                            if (_dataSheetSource.Rows.Count > 0)
                            {
                                if (_dynamicSource.Rows[k][1].ToString() == _dataSheetSource.Rows[stt - 1][1].ToString() && _dynamicSource.Rows[k][2].ToString() == phase.ToString())
                                {
                                    ws.Cells.Rows[i][j].Value = _dynamicSource.Rows[k][0];
                                }
                            }
                        }
                    }
                }


                //
                int phaseSum = 0;
                for (int j = dynamicCollOffset; j < maxDynamicCollCount + dynamicCollOffset; j++)
                {
                    string topCellName = ws.Cells.Rows[dynamicRowOffset + 1][j].Name;
                    string botCellName = ws.Cells.Rows[dynamicRowOffset + _dataSheetSource.Rows.Count][j].Name;
                    var cell = ws.Cells.Rows[rowEnd][j];
                    cell.Formula = "=SUM(" + topCellName + ":" + botCellName + ")";
                    var style = cell.GetStyle();
                    style.ShrinkToFit = true;
                    cell.SetStyle(style);
                }


            }
        }
        private async Task<MemoryStream> CreateExcelFileDynamicColumn(ReportInfo info)
        {
            var fileAndDesign = await CreateExcelFileAndDesignDynamicColumn(info);
            DynamicColumnFomart(fileAndDesign.designWord.Workbook, fileAndDesign.data);
            MemoryStream str = new MemoryStream();
            fileAndDesign.designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
            return str;
        }
        public async Task<MemoryStream> GetReportFileDynamicColumn(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFileDynamicColumn(info);
                    break;
                case FileTypeConst.Pdf:
                    str = await CreateWordFile(info);
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }
            return str;
        }





        public async Task<dynamic> CreateExcelFileAndDesignPmGeneralExcel(ReportInfo info)
        {
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            //data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns["Id"], data.Tables[0].Columns["CustomerTypeCode"], true));
            Workbook designer = new Workbook(directionReport + info.PathName);


            WorkbookDesigner designWord = new WorkbookDesigner(designer);

            foreach (var item in info.Values)
            {
                designWord.SetDataSource(item.Name, item.Value);
            }

            int TableCount = data.Tables.Count;

            for (int i = 0; i < TableCount; i++)
            {
                int rows = data.Tables[i].Rows.Count;
                int cols = data.Tables[i].Columns.Count;

                for (int row = 0; row < rows; row++)
                    for (int col = 0; col < cols; col++)
                    {
                        var obj = data.Tables[i].Rows[row][col];
                        if (obj.GetType() == typeof(string))
                        {
                            string _value = obj.ToString();
                            bool check = _value.StartsWith('=') ||
                                    _value.StartsWith('+') ||
                                    _value.StartsWith('-') ||
                                    _value.StartsWith('@');

                            if (check)
                            {
                                data.Tables[i].Rows[row][col] = _value.Insert(0, "'");
                            }
                        }
                    }
            }
            designWord.SetDataSource(data);

            designWord.Process(false);
            designWord.Workbook.FileName = info.PathName;
            designWord.Workbook.FileFormat = FileFormatType.Xlsx;
            designWord.Workbook.Settings.CalcMode = CalcModeType.Automatic;
            designWord.Workbook.Settings.RecalculateBeforeSave = true;
            designWord.Workbook.Settings.ReCalculateOnOpen = true;
            designWord.Workbook.Settings.CheckCustomNumberFormat = true;




            return new
            {
                designWord = designWord,
                data = data
            };
        }
        void PmGeneralExcelFomart(Workbook wb, DataSet data)
        {
            var _dataSheetSource = data.Tables[0];
            var _dynamicSource = data.Tables[1];
            foreach (var ws in wb.Worksheets)
            {
                int rowBegin, rowEnd, colBegin, colEnd;
                if (ws.Cells.FirstCell == null)
                {
                    continue;
                }

                rowBegin = ws.Cells.FirstCell.Row;
                rowEnd = ws.Cells.LastCell.Row;
                colBegin = ws.Cells.FirstCell.Column;
                colEnd = ws.Cells.MaxColumn;

                int dynamicCollOffset = -1, dynamicRowOffset = -1;

                //Tìm vị trí chèn
                for (int i = rowBegin; i < rowEnd; i++)
                {
                    for (int j = colBegin; j < colEnd; j++)
                    {
                        if (ws.Cells.Rows[i][j].Value != null)
                        {
                            string regex = @"%%PRINT_NAME";
                            Match match = Regex.Match(ws.Cells.Rows[i][j].Value.ToString(), regex);
                            if (match.Success)
                            {
                                dynamicRowOffset = i;
                                dynamicCollOffset = j;
                                goto findDynamicPositionDone;
                            }
                        }
                    }
                }

            findDynamicPositionDone:;

                if (dynamicCollOffset == -1 || dynamicRowOffset == -1)
                {
                    return;
                }

                //Tìm số lượng cột chèn thêm
                int maxDynamicCollCount = _dynamicSource.Rows.Count;
                int maxRowInDynamicSouce = _dynamicSource.Columns.Count;

                //Chèn thêm cột dựa vào số lượng cột đã tìm được
                for (int i = 0; i < maxDynamicCollCount - 1; i++)
                {
                    ws.Cells.InsertColumn(dynamicCollOffset + i, true);
                }

                //Điền tên ấn phẩm vào tên cột
                int index = 0;
                for (int i = dynamicCollOffset; i < maxDynamicCollCount + dynamicCollOffset; i++)
                {
                    ws.Cells.Rows[dynamicRowOffset][i].Value = _dynamicSource.Rows[index++][1];
                }

                int rowDyInd = 0, rowGrInd = 0;
                //Điền số lượng vào từng ấn phẩm1
                for (int i = dynamicCollOffset; i < maxDynamicCollCount + dynamicCollOffset; i++)
                {
                    rowDyInd = 0;
                    for (int j = dynamicRowOffset + 1; j <= dynamicRowOffset + _dataSheetSource.Rows.Count; j++)
                    {

                        if (
                            _dataSheetSource.Rows[rowDyInd][0].ToString() == _dynamicSource.Rows[rowGrInd][0].ToString()
                            &&
                            _dataSheetSource.Rows[rowDyInd][8].ToString() == _dynamicSource.Rows[rowGrInd][3].ToString()
                            )
                        {
                            ws.Cells.Rows[j][i].Value = _dynamicSource.Rows[rowGrInd][2];
                        }
                        else
                        {
                            ws.Cells.Rows[j][i].Value = 0;
                        }
                        rowDyInd++;
                    }
                    rowGrInd++;
                }

                int removedColCount = 0;
                //Gộp cột trùng
                PM_GopCotTrung(dynamicCollOffset, maxDynamicCollCount + dynamicCollOffset, dynamicRowOffset, dynamicRowOffset + _dataSheetSource.Rows.Count, ws, ref removedColCount);

                for (int j = dynamicCollOffset; j < maxDynamicCollCount + dynamicCollOffset - removedColCount; j++)
                {
                    string topCellName = ws.Cells.Rows[dynamicRowOffset + 1][j].Name;
                    string botCellName = ws.Cells.Rows[dynamicRowOffset + _dataSheetSource.Rows.Count][j].Name;
                    var cell = ws.Cells.Rows[rowEnd][j];
                    cell.Formula = "=SUM(" + topCellName + ":" + botCellName + ")";
                    var style = cell.GetStyle();
                    style.ShrinkToFit = true;
                    cell.SetStyle(style);
                }
            }
        }

        private void PM_GopCotTrung(int colStart, int colEnd, int rowStart, int rowEnd, Worksheet ws, ref int removedColCount)
        {
            if (colStart > colEnd - 1)
            {
                return;
            }
            //check trung cot
            if (ws.Cells.Rows[rowStart][colStart].Value.ToString() == ws.Cells.Rows[rowStart][colStart + 1].Value.ToString())
            {
                //gop cot
                for (int m = rowStart + 1; m < rowEnd; m++)
                {
                    long a = 0, b = 0;
                    Int64.TryParse(ws.Cells.Rows[m][colStart].Value.ToString(), out a);
                    Int64.TryParse(ws.Cells.Rows[m][colStart + 1].Value.ToString(), out b);
                    ws.Cells.Rows[m][colStart].Value = Math.Max(a, b);
                }
                ws.Cells.DeleteColumn(colStart + 1, true);
                removedColCount = removedColCount + 1;
                PM_GopCotTrung(colStart, colEnd - 1, rowStart, rowEnd, ws, ref removedColCount);
            }
            else
            {
                PM_GopCotTrung(colStart + 1, colEnd, rowStart, rowEnd, ws, ref removedColCount);
            }
        }

        private async Task<MemoryStream> CreateExcelFilePmGeneralExcel(ReportInfo info)
        {
            var fileAndDesign = await CreateExcelFileAndDesignPmGeneralExcel(info);
            PmGeneralExcelFomart(fileAndDesign.designWord.Workbook, fileAndDesign.data);
            MemoryStream str = new MemoryStream();
            fileAndDesign.designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
            return str;
        }
        public async Task<MemoryStream> GetReportFilePmGeneralExcel(ReportInfo info)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    str = await CreateExcelFilePmGeneralExcel(info);
                    break;
                case FileTypeConst.Pdf:
                    str = await CreateWordFile(info);
                    break;
                case FileTypeConst.Word:
                    str = await CreateWordFile(info);
                    break;
            }
            return str;
        }


















        public async Task<MemoryStream> GetPivotReport(ReportInfo info)
        {
            var designWord = await CreatePivotExcelFile(info);
            MemoryStream str = new MemoryStream();
            designWord.Workbook.Save(str, Aspose.Cells.SaveFormat.Xlsx);
            return str;
        }
        public async Task<WorkbookDesigner> CreatePivotExcelFile(ReportInfo info)
        {
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            Workbook designer = new Workbook(directionReport + info.PathName);
            WorkbookDesigner designWord = new WorkbookDesigner(designer);
            foreach (var item in info.Values)
            {
                designWord.SetDataSource(item.Name, item.Value);
            }

            int TableCount = data.Tables.Count;
            for (int i = 0; i < TableCount; i++)
            {
                int rows = data.Tables[i].Rows.Count;
                int cols = data.Tables[i].Columns.Count;

                for (int row = 0; row < rows; row++)
                    for (int col = 0; col < cols; col++)
                    {
                        var obj = data.Tables[i].Rows[row][col];
                        if (obj.GetType() == typeof(string))
                        {
                            string _value = obj.ToString();
                            bool check = _value.StartsWith('=') ||
                                    _value.StartsWith('+') ||
                                    _value.StartsWith('-') ||
                                    _value.StartsWith('@');

                            if (check)
                            {
                                data.Tables[i].Rows[row][col] = _value.Insert(0, "'");
                            }
                        }
                    }

            }
            designWord.SetDataSource(data);

            designWord.Process(false);
            designWord.Workbook.FileName = info.PathName;
            designWord.Workbook.FileFormat = FileFormatType.Xlsx;
            designWord.Workbook.Settings.CalcMode = CalcModeType.Automatic;
            designWord.Workbook.Settings.RecalculateBeforeSave = true;
            designWord.Workbook.Settings.ReCalculateOnOpen = true;
            designWord.Workbook.Settings.CheckCustomNumberFormat = true;

            InsertPivotData(designWord.Workbook, data);

            return designWord;
        }
        private void InsertPivotData(Workbook wb, DataSet data)
        {
            Worksheet ws = wb.Worksheets[0];
            if (ws.Cells.FirstCell == null)
            {
                return;
            }

            DataTable rowsForPivot = data.Tables[0];
            DataTable columnsForPivot = data.Tables[1];
            DataTable cellsForPivot = data.Tables[2];
            dynamic defaultCellValue = data.Tables[3].Rows[0][0];

            FindOptions opts = new FindOptions
            {
                LookInType = LookInType.Values,
                LookAtType = LookAtType.EntireContent
            };

            Cell dynamicRow = ws.Cells.Find("##DYNAMIC_ROW", null, opts);
            // insert new column after this column
            Cell dynamicCol = ws.Cells.Find("##DYNAMIC_COL", null, opts);

            int pivotRowsCount = rowsForPivot.Rows.Count;
            int pivotColsCount = columnsForPivot.Rows.Count;

            for (int i = 0; i < pivotColsCount; i++)
            {
                // Insert new column

                var insColPosition = dynamicCol.Column + i + 1;
                ws.Cells.InsertColumn(insColPosition, true);

                // Copy cells style from template column to new column
                ws.Cells.CopyColumn(ws.Cells, dynamicCol.Column, insColPosition);

                // Insert column name

                var colName = columnsForPivot.Rows[i][1]; // columnsForPivot.Rows[rowIndex][columnIndex]
                ws.Cells.Rows[dynamicCol.Row][insColPosition].Value = colName;

                // Insert cell value for new column

                var colID = columnsForPivot.Rows[i][0].ToString();

                for (int j = 0; j < pivotRowsCount; j++)
                {
                    var rowIndex = dynamicRow.Row + j + 1;
                    var rowID = ws.Cells.Rows[rowIndex][insColPosition].Value;

                    var result = cellsForPivot.Rows.Cast<DataRow>().FirstOrDefault(
                        r => r.Field<dynamic>("ROW_ID").ToString() == rowID.ToString() && r.Field<dynamic>("COL_ID").ToString() == colID.ToString());

                    var cellValue = result != null ? result.Field<dynamic>("CELL_VALUE") : defaultCellValue;

                    ws.Cells.Rows[rowIndex][insColPosition].Value = cellValue;
                }
            }

            // Delete template row and column
            ws.Cells.DeleteColumn(dynamicCol.Column);
            ws.Cells.DeleteRow(dynamicRow.Row);
        }

        public async Task<MemoryStream> GetReportWordGroupFile(ReportInfo info, string groupId)
        {
            MemoryStream str = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    str = await CreateWordGroupFile(info, groupId);

                    break;
                case FileTypeConst.Word:
                    str = await CreateWordGroupFile(info, groupId);
                    break;
            }




            return str;
        }
        private async Task<MemoryStream> CreateWordGroupFile(ReportInfo info, string groupId)
        {
            CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            DataSet data = await GetDataFromStoreToReport(info.StoreName, info.Parameters);
            data.Relations.Add(new DataRelation("CustomerType_Customer", data.Tables[1].Columns[groupId], data.Tables[0].Columns[groupId], true));

            Document doc = new Document(directionReport + info.PathName);


            doc.MailMerge.CleanupParagraphsWithPunctuationMarks = true;
            doc.MailMerge.CleanupOptions = MailMergeCleanupOptions.RemoveUnusedFields | MailMergeCleanupOptions.RemoveUnusedRegions;

            doc.MailMerge.Execute(info.Values.Select(x => x.Name).ToArray(), info.Values.Select(x => x.Value).ToArray());


            doc.MailMerge.ExecuteWithRegions(data);


            MemoryStream stream = new MemoryStream();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Pdf:
                    doc.Save(stream, Aspose.Words.SaveFormat.Pdf);
                    break;
                case FileTypeConst.Word:
                    doc.Save(stream, Aspose.Words.SaveFormat.Docx);
                    break;
            }


            return stream;

        }
    }
}

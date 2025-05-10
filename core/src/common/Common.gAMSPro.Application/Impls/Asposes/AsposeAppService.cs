using Abp.Application.Services;
using Abp.AspNetZeroCore.Net;
using Abp.Authorization;
using Abp.UI;
using Common.gAMSPro.Web.Controllers.Intfs.Asposes;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Helper;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using GSOFTcore.gAMSPro.Report;
using GSOFTcore.gAMSPro.Report.Dto;
using GSOFTcore.gAMSPro.Storage;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.AsposeSample
{
	[AbpAuthorize]
	public class AsposeAppService : ApplicationService, IAsposeAppService
	{
		private readonly IReportExporter _customReportFile;
		private readonly IStoreProcedureProvider _storeProcedureProvider;
		private readonly IDetailLoggerHelper detailLoggerHelper;
		private readonly ITempFileCacheManager _tempFileCacheManager;

		public AsposeAppService(IReportExporter _customReportFile, ITempFileCacheManager _tempFileCacheManager, IStoreProcedureProvider _storeProcedureProvider, IDetailLoggerHelper detailLoggerHelper)
		{
			this._tempFileCacheManager = _tempFileCacheManager;
			this._customReportFile = _customReportFile;
			this._storeProcedureProvider = _storeProcedureProvider;
			this.detailLoggerHelper = detailLoggerHelper;
		}

		public async Task<FileDto> GetReport(ReportInfo info)
		{
			try
			{
				// TIENLEE 04-06-2022 Vá lỗi Directory Traversal
				if (info.PathName != "")
				{
					info.PathName = info.PathName.Replace(@"/..", @"").Replace(@"..", @"/").Replace(@"//", @"/"); 
				}

				var key = detailLoggerHelper.StartLog("/api/Aspose/GetReport");

				var reportByteArray = await _customReportFile.GetReportFile(info);
				FileDto file = new FileDto();

				var fileName = info.PathName.Substring(info.PathName.LastIndexOf("/") + 1);

				if (info.FileName != null)
				{
					fileName = info.FileName;
				}
				fileName = fileName.Substring(0, fileName.LastIndexOf(".")) + "-" + Guid.NewGuid().ToString();

				switch (info.TypeExport.ToLower())
				{
					case FileTypeConst.Excel:
						file = new FileDto(fileName + ".xlsx", MimeTypeNames.ApplicationVndMsExcel);
						break;
					case FileTypeConst.Pdf:
						file = new FileDto(fileName + ".pdf", MimeTypeNames.ApplicationPdf);
						break;
					case FileTypeConst.Word:
						file = new FileDto(fileName + ".docx", MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument);
						break;
				}

				_tempFileCacheManager.SetFile(file.FileToken, reportByteArray.ToArray());
				detailLoggerHelper.EndLog(key);
				return file;
			}
			catch (Exception e)
			{
				if (e.Message.Contains("Could not find file"))
				{
					throw new UserFriendlyException(message: "Could not find file " + info.PathName + ".");
				}
                else
                {
					throw new UserFriendlyException(message: e.Message);
				}
			}
		}

		public async Task<FileDto> GetReportMultiSheet(ReportInfo info)
		{
			try
			{
				// TIENLEE 04-06-2022 Vá lỗi Directory Traversal
				if (info.PathName != "")
				{
					info.PathName = info.PathName.Replace(@"/..", @"").Replace(@"..", @"/").Replace(@"//", @"/"); 
				}

				var key = detailLoggerHelper.StartLog("/api/Aspose/GetReport");

				var reportByteArray = await _customReportFile.GetReportFileMultiSheet(info);
				FileDto file = new FileDto();

				var fileName = info.PathName.Substring(info.PathName.LastIndexOf("/") + 1);

				if (info.FileName != null)
				{
					fileName = info.FileName;
				}
				fileName = fileName.Substring(0, fileName.LastIndexOf(".")) + "-" + Guid.NewGuid().ToString();

				switch (info.TypeExport.ToLower())
				{
					case FileTypeConst.Excel:
						file = new FileDto(fileName + ".xlsx", MimeTypeNames.ApplicationVndMsExcel);
						break;
					case FileTypeConst.Pdf:
						file = new FileDto(fileName + ".pdf", MimeTypeNames.ApplicationPdf);
						break;
					case FileTypeConst.Word:
						file = new FileDto(fileName + ".docx", MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument);
						break;
				}

				_tempFileCacheManager.SetFile(file.FileToken, reportByteArray.ToArray());
				detailLoggerHelper.EndLog(key);
				return file;
			}
			catch (Exception e)
			{
				if (e.Message.Contains("Could not find file"))
				{
					throw new UserFriendlyException(message: "Could not find file " + info.PathName + ".");
				}
				else
				{
					throw new UserFriendlyException(message: e.Message);
				}
			}
		}

		public FileDto GetReportFromHTML(ReportHtmlInfo info)
		{
			var reportByteArray = _customReportFile.GetReportFileFromHtml(info);
			FileDto file = new FileDto();
			var fileName = info.FileName + "-" + Guid.NewGuid().ToString();
			switch (info.TypeExport.ToLower())
			{
				case FileTypeConst.Excel:
					file = new FileDto(fileName + ".xlsx", MimeTypeNames.ApplicationVndMsExcel);
					break;
				case FileTypeConst.Pdf:
					file = new FileDto(fileName + ".pdf", MimeTypeNames.ApplicationPdf);
					break;
				case FileTypeConst.Word:
					file = new FileDto(fileName + ".docx", MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument);
					break;
			}

			_tempFileCacheManager.SetFile(file.FileToken, reportByteArray.ToArray());
			return file;
		}
		//Tu begin
		public async Task<List<ReportTable>> GetDataFromStore(ReportInfo store)
		{
			try
			{
				var dataSet = await _storeProcedureProvider.GetMultiDataFromStoredProcedure(store.StoreName, store.Parameters);

				ReportTable valueTable = new ReportTable();

				ReportRow rows = new ReportRow();
				List<string> rowData = new List<string>();
				valueTable.TableName = "table0";

				foreach (var item in store.Values)
				{
					ReportColumn col = new ReportColumn
					{
						ColName = item.Name,
						KeyName = ReportTemplateConst.OpenKey + valueTable.TableName + "." + item.Name + ReportTemplateConst.CloseKey
					};
					valueTable.Columns.Add(col);

					rows.Cells.Add(item.Value?.ToString());
				}
				valueTable.Rows.Add(rows);

				List<ReportTable> lstData = DataTableHelper.ConvertDatasetToList(dataSet);

				lstData.Insert(0, valueTable);



				//List<List<List<ReportNoteDto>>> lstData = new List<List<List<ReportNoteDto>>>();
				//foreach (DataTable item in dataSet.Tables)
				//{

				//    var tmp = DataTableHelper.ConvertDatatableToList(item);
				//    lstData.Add(tmp);
				//}


				return lstData;
			}
			catch (Exception e) { throw e; }
		}
        public async Task<FileDto> GetReportCustomFomart(ReportInfo info)
        {
            try
            {
                var reportByteArray = await _customReportFile.GetReportFileCustomFomart(info);
                return CreateFileDtoFromStream(info, reportByteArray);
            }
            catch (Exception e)
            {
                throw new UserFriendlyException(message: e.Message);
            }
        }
        //truongnv
        public async Task<FileDto> GetReport_BCKH_CustomFomart(ReportInfo info)
        {
            try
            {
                var reportByteArray = await _customReportFile.GetReportFile_BCKH_CustomFomart(info);
                return CreateFileDtoFromStream(info, reportByteArray);
            }
            catch (Exception e)
            {
                throw new UserFriendlyException(message: e.Message);
            }
        }
        private FileDto CreateFileDtoFromStream(ReportInfo info, System.IO.MemoryStream reportByteArray)
        {
            FileDto file = new FileDto();

            var fileName = info.PathName.Substring(info.PathName.LastIndexOf("/") + 1);

            if (info.FileName != null)
            {
                fileName = info.FileName;
            }
            fileName = fileName.Substring(0, fileName.LastIndexOf(".")) + "-" + Guid.NewGuid().ToString();

            switch (info.TypeExport.ToLower())
            {
                case FileTypeConst.Excel:
                    file = new FileDto(fileName + ".xlsx", MimeTypeNames.ApplicationVndMsExcel);
                    break;
                case FileTypeConst.Pdf:
                    file = new FileDto(fileName + ".pdf", MimeTypeNames.ApplicationPdf);
                    break;
                case FileTypeConst.Word:
                    file = new FileDto(fileName + ".docx", MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument);
                    break;
            }
            _tempFileCacheManager.SetFile(file.FileToken, reportByteArray.ToArray());
            return file;
        }
		//luatndv 18/03/2022 begin
		public async Task<byte[]> GetFileFromStore(ReportInfo store)
		{
			try
			{
				//var dataSet = await _storeProcedureProvider.GetMultiDataFromStoredProcedure(store.StoreName, store.Parameters);

				//string QRcode = store.FileName.Substring(5,10);
				//int a = store.FileName.IndexOf("Q");
				String dirPath = "./QRCode";
				bool exist = Directory.Exists(dirPath);
				if (!exist)
				{
					

					Directory.CreateDirectory(dirPath);
				}
				for (int i = 0; i < store.Values.Count; i++)
				{
					var base64 = store.Values[i].Value.ToString();
					var name = store.Parameters[i].Value.ToString().Split("\\n");
					Image img = Base64ToImage(base64);
					Random rnd = new Random();
					int scl =rnd.Next(170,450);
					Bitmap bitmapimage = new Bitmap(170, 170);
					Graphics bitmapGraphics = Graphics.FromImage(bitmapimage);
					bitmapGraphics.CompositingMode = CompositingMode.SourceOver;
					bitmapGraphics.TextRenderingHint = TextRenderingHint.AntiAlias;  // text is now anti-aliased
					bitmapGraphics.SmoothingMode = SmoothingMode.HighQuality;
					bitmapGraphics.DrawImage(img, 0, 0);
					//  DrawString("test", new Font("Arial", scl * 9 / 10, GraphicsUnit.Pixel), Brushes.Black, new Point(0, 0));
					bitmapimage.Save(dirPath+"/"+name[0].Remove(0,6) + ".eps", ImageFormat.Jpeg);
					bitmapGraphics.Dispose();
				}
				ZipFile.CreateFromDirectory(dirPath, "QRCode.zip", CompressionLevel.Optimal, false);
				
				
				
				
				return File.ReadAllBytes("QRCode.zip");
			}
			catch (Exception e) { throw e; }
			finally
            {
				String dirPath = "./QRCode";
				if (Directory.Exists(dirPath))
				{
					Directory.Delete(dirPath, true);
				}
				if (File.Exists("QRCode.zip"))
				{
					File.Delete("QRCode.zip");
				}
			}
		}
		public static Image Base64ToImage(string base64String)
		{
			// Convert base 64 string to byte[]
			byte[] imageBytes = Convert.FromBase64String(base64String);
			// Convert byte[] to Image
			using (var ms = new MemoryStream(imageBytes, 0, imageBytes.Length))
			{
				Image image = Image.FromStream(ms, true);
				return image;
			}
		}
		//luatndv 18/03/2022 end
		#region Private

		#endregion
		//Tu end
	}
}

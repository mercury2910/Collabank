using Abp;
using Abp.Application.Services;
using Abp.AspNetZeroCore.Net;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Dependency;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Json;
using Abp.MultiTenancy;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Runtime.Session;
using Abp.Threading;
using Core.gAMSPro.Configuration;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Consts;
using Core.gAMSPro.CoreModule.Helper;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.ModelHelpers;
using GSOFTcore.gAMSPro.MultiTenancy;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Core.gAMSPro
{
    /// <summary>
    /// Derive your application services from this class.
    /// </summary>
	[AbpAuthorize]
    public abstract class gAMSProCoreAppServiceBase : ApplicationService
    {
        public TenantManager TenantManager { get; set; }

        public UserManager UserManager { get; set; }

        protected IStoreProcedureProvider storeProcedureProvider;

        private readonly ITempFileCacheManager tempFileCacheManager;

        private readonly string _systemRootPath;

        private readonly IMemoryCache memoryCache;

        private IHttpContextAccessor httpContextAccessor;

        private readonly INotificationPublisher notificationPublisher;

        private readonly IEmailSender emailSender;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IGuidGenerator _guidGenerator;
		private readonly INotificationStore _notificationStore;
        protected readonly IConfigurationRoot appConfiguration;


        protected gAMSProCoreAppServiceBase()
        {
            LocalizationSourceName = gAMSProConsts.LocalizationSourceName;
            tempFileCacheManager = IocManager.Instance.Resolve<ITempFileCacheManager>();
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
            memoryCache = IocManager.Instance.Resolve<IMemoryCache>();
            var env = IocManager.Instance.Resolve<IHostingEnvironment>();
            _systemRootPath = env.ContentRootPath + "/wwwroot/";

            httpContextAccessor = IocManager.Instance.Resolve<IHttpContextAccessor>();
            notificationPublisher = IocManager.Instance.Resolve<INotificationPublisher>();
            emailSender = IocManager.Instance.Resolve<IEmailSender>();
			_unitOfWorkManager = IocManager.Instance.Resolve<IUnitOfWorkManager>();
			_guidGenerator = IocManager.Instance.Resolve<IGuidGenerator>();
			_notificationStore = IocManager.Instance.Resolve<INotificationStore>();
            appConfiguration = env.GetAppConfiguration();
        }

        protected virtual async Task<User> GetCurrentUserAsync()
        {
            var user = await UserManager.FindByIdAsync(AbpSession.GetUserId().ToString());
            if (user == null)
            {
                throw new Exception("There is no current user!");
            }

            return user;
        }

        public string GetClaimValue(string claimKey)
        {
            var claims = httpContextAccessor.HttpContext?.User.Identities.First().Claims;
            return claims.FirstOrDefault(x => x.Type == claimKey)?.Value;
        }

        protected async Task<List<string>> GetBranchsChildIdModel(string branchId = null, bool? independentUnit = false)
        {
            if (independentUnit == null)
            {
                independentUnit = false;
            }
            var currentUser = GetCurrentUser();
            List<string> branchs = null;

            if (independentUnit.Value)
            {
                branchs = new List<string>()
                {
                    branchId ?? currentUser.SubbrId
                };
            }
            else
            {
                if (branchId.IsNullOrWhiteSpace())
                {
                    var branchInmemory = memoryCache.Get<List<string>>($"Branchs_{AbpSession.UserId}");
                    if (branchInmemory == null)
                    {
                        branchInmemory = (await storeProcedureProvider
                        .GetDataFromStoredProcedure<CM_BRANCH_GETCHILDIDModel>(CoreStoreProcedureConsts.CM_BRANCH_GETCHILDID, new { BRANCH_ID = currentUser.SubbrId }))
                        .Select(x => x.BRANCH_ID)
                        .ToList();
                        memoryCache.Set<List<string>>($"Branchs_{AbpSession.UserId}", branchInmemory);
                    }
                    return branchInmemory;
                }

                branchs = (await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_GETCHILDIDModel>(CoreStoreProcedureConsts.CM_BRANCH_GETCHILDID, new { BRANCH_ID = branchId }))
                .Select(x => x.BRANCH_ID)
                .ToList();

            }
            return branchs;
        }

        protected string GetCurrentUserName()
        {
            return httpContextAccessor.HttpContext?.User?.Identity?.Name;
        }

        protected DateTime GetCurrentDateTime()
        {
            return DateTime.Now;
        }

        protected string GetFileName(string filePath)
        {
            string fileName = null;
            if (filePath != null)
            {
                filePath = filePath.Replace("\\", "/");
                fileName = filePath.Substring(filePath.LastIndexOf("/") + 1);
            }
            return fileName;
        }

        protected CM_ATTACH_FILE_ENTITY CreateAttachFileEntity(string attachId, string type, string refId, string filePath, string filePathOld = "", string index = "0", string notes = "")
        {
            var fileNameOld = GetFileName(filePathOld);

            if (!filePath.IsNullOrWhiteSpace() && filePath != "/")
            {
                var fi = new FileInfo(_systemRootPath + filePath);

                var filePathNew = fi.FullName.Replace("\\", "/");

                filePathNew = filePathNew.Substring(filePathNew.IndexOf("wwwroot/") + 8);
                filePathNew = filePathNew.Replace("/" + fi.Name, "");

                if (filePathOld.IsNullOrWhiteSpace())
                {
                    filePathOld = null;
                    fileNameOld = null;
                }
                else
                {
                    filePathOld = filePathOld.Replace("\\", "/");
                    filePathOld = filePathOld.Replace("/" + fileNameOld, "");
                }

                return new CM_ATTACH_FILE_ENTITY()
                {
                    ATTACH_ID = attachId,
                    TYPE = type,
                    REF_ID = refId,
                    FILE_NAME_OLD = fileNameOld,
                    FILE_NAME_NEW = fi.Name,
                    PATH_OLD = filePathOld,
                    PATH_NEW = filePathNew,
                    FILE_SIZE = fi.Exists ? fi.Length : 0,
                    FILE_TYPE = fi.Extension,
                    ATTACH_DT = DateTime.Now,
                    EMP_ID = GetCurrentUserName(),
                    INDEX = index,
                    NOTES = notes
                };
            }

            return new CM_ATTACH_FILE_ENTITY()
            {
                ATTACH_ID = attachId,
                TYPE = type,
                REF_ID = refId,
                FILE_NAME_OLD = fileNameOld,
                FILE_NAME_NEW = null,
                PATH_OLD = filePathOld,
                PATH_NEW = null,
                FILE_SIZE = null,
                FILE_TYPE = null,
                ATTACH_DT = DateTime.Now,
                EMP_ID = GetCurrentUserName(),
                INDEX = index,
                NOTES = notes
            };
        }

        protected List<string> GetFilesPhysics(CM_ATTACH_FILE_ENTITY attachFile)
        {
            if (attachFile == null)
            {
                return new List<string>();
            }
            var names = (attachFile?.FILE_NAME_NEW ?? "").Split("|");
            var paths = (attachFile?.PATH_NEW ?? "").Split("|");
            var m = Math.Min(names.Length, paths.Length);
            var result = new List<string>();
            for (var i = 0; i < m; i++)
            {
                result.Add(paths[i] + "/" + names[i]);
            }
            return result;
        }
        protected string[] SplitPathAndName(string filePath)
        {
            filePath = filePath.Replace("\\", "/");
            string[] res = new string[2];
            res[0] = filePath.Substring(0, filePath.LastIndexOf("/"));
            res[1] = filePath.Substring(filePath.LastIndexOf("/") + 1);
            return res;
        }

        protected string[] SplitFilenameAndEtx(string fileName)
        {
            string[] res = new string[2];
            res[0] = fileName.Substring(0, fileName.LastIndexOf("."));
            res[1] = fileName.Substring(fileName.LastIndexOf(".") + 1);
            return res;
        }

        protected async Task<InsertResult> CM_ATTACH_FILE_Ins_New(CM_ATTACH_FILE_ENTITY attachFile, List<CM_ATTACH_FILE_ENTITY> childs, string ids)
        {
            CM_ATTACH_FILE attachf = new CM_ATTACH_FILE();
            var fileNames = string.Join("|", GetFilesPhysics(attachFile));
            attachf.FILE_ATTACHMENT = fileNames;
            attachf.FILE_ATTACHMENT_OLD = attachFile.FILE_NAME_OLD;
            attachf.ATTACH_ID = attachFile.ATTACH_ID;
            attachf.TYPE = attachFile.TYPE;
            attachf.INDEX = attachFile.INDEX;

            List<CM_ATTACH_FILE> cs = new List<CM_ATTACH_FILE>();
            foreach (var child in childs)
            {
                CM_ATTACH_FILE cattachf = new CM_ATTACH_FILE();
                fileNames = string.Join("|", GetFilesPhysics(child));
                cattachf.FILE_ATTACHMENT = fileNames;
                cattachf.FILE_ATTACHMENT_OLD = child.FILE_NAME_OLD;
                cattachf.ATTACH_ID = child.ATTACH_ID;
                cattachf.TYPE = child.TYPE;
                cattachf.INDEX = child.INDEX;
                cs.Add(cattachf);
            }

            return await CM_ATTACH_FILE_Ins(attachf, cs, ids);
        }

        protected async Task<InsertResult> CM_ATTACH_FILE_Ins<T>(ICM_ATTACH_FILE attachFile, List<T> childs = null, string ids = null) where T : class, ICM_ATTACH_FILE
        {
            if (ids.IsNullOrWhiteSpace())
            {
                return null;
            }

            var idLists = new List<string>();
            idLists = ids.Split(",").ToList();

            var masterId = idLists.First();

            idLists = idLists.Skip(1).ToList();

            CM_ATTACH_FILE_ENTITY attachFileModel = new CM_ATTACH_FILE_ENTITY();

            attachFile.FILE_ATTACHMENT = string.Join("|", (attachFile.FILE_ATTACHMENT ?? "").Split("|").Select(x => x.Trim()));
            List<string> listFileAttachment = attachFile.FILE_ATTACHMENT != null ? attachFile.FILE_ATTACHMENT.Split('|').ToList() : new List<string>();
            if (listFileAttachment.Count == 0)
            {
                listFileAttachment.Add("");
            }
            List<string> listFileAttachmentOld = attachFile.FILE_ATTACHMENT_OLD != null ? attachFile.FILE_ATTACHMENT_OLD.Split('|').ToList() : new List<string>();
            if (listFileAttachmentOld.Count == 0)
            {
                listFileAttachmentOld.Add("");
            }
            var m = Math.Min(listFileAttachment.Count, listFileAttachmentOld.Count);
            for (var i = 0; i < m; i++)
            {
                var item = listFileAttachment[i];
                var NewAttachFileModel = CreateAttachFileEntity(attachFile.ATTACH_ID, attachFile.TYPE, masterId, item, listFileAttachmentOld[i]);
                attachFileModel = new CM_ATTACH_FILE_ENTITY()
                {
                    ATTACH_ID = NewAttachFileModel.ATTACH_ID,
                    TYPE = NewAttachFileModel.TYPE,
                    REF_ID = NewAttachFileModel.REF_ID,
                    FILE_NAME_OLD = attachFileModel.FILE_NAME_OLD + "|" + NewAttachFileModel.FILE_NAME_OLD,
                    FILE_NAME_NEW = attachFileModel.FILE_NAME_NEW + "|" + NewAttachFileModel.FILE_NAME_NEW,
                    PATH_OLD = attachFileModel.PATH_OLD + "|" + NewAttachFileModel.PATH_OLD,
                    PATH_NEW = attachFileModel.PATH_NEW + "|" + NewAttachFileModel.PATH_NEW,
                    FILE_SIZE = attachFileModel.FILE_SIZE + NewAttachFileModel.FILE_SIZE,
                    FILE_TYPE = attachFileModel.FILE_TYPE + "|" + NewAttachFileModel.FILE_TYPE,
                    ATTACH_DT = DateTime.Now,
                    EMP_ID = GetCurrentUserName(),
                    INDEX = attachFile.INDEX,
                    NOTES = NewAttachFileModel.NOTES
                };
            }


            if (childs != null && idLists.Count == childs.Count)
            {
                var fileChilds = new List<CM_ATTACH_FILE_ENTITY>();

                for (var i = 0; i < childs.Count; i++)
                {
                    CM_ATTACH_FILE_ENTITY fileDetail = new CM_ATTACH_FILE_ENTITY();
                    List<string> lstFile = childs[i].FILE_ATTACHMENT != null ? childs[i].FILE_ATTACHMENT.Split('|').ToList() : new List<string>();
                    List<string> lstFileOld = childs[i].FILE_ATTACHMENT_OLD != null ? childs[i].FILE_ATTACHMENT_OLD.Split('|').ToList() : new List<string>();

                    if (lstFile.Count == 0)
                    {
                        lstFile.Add("");
                    }

                    if (lstFileOld.Count == 0)
                    {
                        lstFileOld.Add("");
                    }

                    m = Math.Min(lstFile.Count, lstFileOld.Count);
                    for (var i2 = 0; i2 < m; i2++)
                    {
                        var item = lstFile[i2];
                        var fileOld = lstFileOld[i2];
                        var x = childs[i];

                        var att = CreateAttachFileEntity(attachFile.ATTACH_ID, x.TYPE, idLists[i], item, lstFileOld[i2]);
                        fileDetail = new CM_ATTACH_FILE_ENTITY()
                        {
                            ATTACH_ID = att.ATTACH_ID,
                            TYPE = att.TYPE,
                            REF_ID = att.REF_ID,
                            FILE_NAME_OLD = fileDetail.FILE_NAME_OLD + "|" + fileOld,
                            FILE_NAME_NEW = fileDetail.FILE_NAME_NEW + "|" + att.FILE_NAME_NEW,
                            PATH_OLD = fileDetail.PATH_OLD + "|" + att.PATH_OLD,
                            PATH_NEW = fileDetail.PATH_NEW + "|" + att.PATH_NEW,
                            FILE_SIZE = fileDetail.FILE_SIZE + att.FILE_SIZE,
                            FILE_TYPE = fileDetail.FILE_TYPE + "|" + att.FILE_TYPE,
                            ATTACH_DT = DateTime.Now,
                            EMP_ID = GetCurrentUserName(),
                            INDEX = childs[i].INDEX,
                            NOTES = att.NOTES
                        };
                    }
                    fileDetail.FILE_NAME_OLD = !fileDetail.FILE_NAME_OLD.IsNullOrEmpty() ? fileDetail.FILE_NAME_OLD.Substring(1, fileDetail.FILE_NAME_OLD.Length - 1) : "";
                    fileDetail.FILE_NAME_NEW = !fileDetail.FILE_NAME_NEW.IsNullOrEmpty() ? fileDetail.FILE_NAME_NEW.Substring(1, fileDetail.FILE_NAME_NEW.Length - 1) : "";
                    fileDetail.PATH_OLD = !fileDetail.PATH_OLD.IsNullOrEmpty() ? fileDetail.PATH_OLD.Substring(1, fileDetail.PATH_OLD.Length - 1) : "";
                    fileDetail.PATH_NEW = !fileDetail.PATH_NEW.IsNullOrEmpty() ? fileDetail.PATH_NEW.Substring(1, fileDetail.PATH_NEW.Length - 1) : "";
                    fileDetail.FILE_TYPE = !fileDetail.FILE_TYPE.IsNullOrEmpty() ? fileDetail.FILE_TYPE.Substring(1, fileDetail.FILE_TYPE.Length - 1) : "";

                    fileDetail.REF_MASTER = masterId;
                    fileChilds.Add(fileDetail);
                }

                attachFileModel.FILE_NAME_OLD = !attachFileModel.FILE_NAME_OLD.IsNullOrEmpty() ? attachFileModel.FILE_NAME_OLD.Substring(1, attachFileModel.FILE_NAME_OLD.Length - 1) : "";

                attachFileModel.FILE_NAME_NEW = !attachFileModel.FILE_NAME_NEW.IsNullOrEmpty() ? attachFileModel.FILE_NAME_NEW.Substring(1, attachFileModel.FILE_NAME_NEW.Length - 1) : "";

                attachFileModel.PATH_OLD = !attachFileModel.PATH_OLD.IsNullOrEmpty() ? attachFileModel.PATH_OLD.Substring(1, attachFileModel.PATH_OLD.Length - 1) : "";
                attachFileModel.PATH_NEW = !attachFileModel.PATH_NEW.IsNullOrEmpty() ? attachFileModel.PATH_NEW.Substring(1, attachFileModel.PATH_NEW.Length - 1) : "";
                attachFileModel.FILE_TYPE = !attachFileModel.FILE_TYPE.IsNullOrEmpty() ? attachFileModel.FILE_TYPE.Substring(1, attachFileModel.FILE_TYPE.Length - 1) : "";
                attachFileModel.REF_MASTER = masterId;

                attachFileModel.AttachDetail = global::Core.gAMSPro.CoreModule.Utils.XmlHelper.ToXmlFromList(fileChilds);
            }


            //if (!attachFile.FILE_ATTACHMENT.IsNullOrEmpty() ? attachFile.FILE_ATTACHMENT.Contains("|") : false || (childs != null && childs.Where(x => !x.FILE_ATTACHMENT.IsNullOrEmpty() ? x.FILE_ATTACHMENT.Contains("|") : false).FirstOrDefault() != null))
            //{

            //    if (childs != null && idLists.Count == childs.Count)
            //    {
            //        var fileChilds = new List<CM_ATTACH_FILE_ENTITY>();

            //        for (var i = 0; i < childs.Count; i++)
            //        {
            //            CM_ATTACH_FILE_ENTITY fileDetail = new CM_ATTACH_FILE_ENTITY();
            //            List<string> lstFile = childs[i].FILE_ATTACHMENT != null ? childs[i].FILE_ATTACHMENT.Split('|').ToList() : new List<string>();
            //            List<string> lstFileOld = childs[i].FILE_ATTACHMENT_OLD != null ? childs[i].FILE_ATTACHMENT_OLD.Split('|').ToList() : new List<string>();

            //            m = Math.Min(lstFile.Count, lstFileOld.Count);
            //            for (var i2 = 0; i2 < m; i2++)
            //            {
            //                var item = lstFile[i2];
            //                var fileOld = lstFileOld[i2];
            //                var x = childs[i];

            //                var att = CreateAttachFileEntity(attachFile.ATTACH_ID, x.TYPE, idLists[i], item, lstFileOld[i2]);
            //                fileDetail = new CM_ATTACH_FILE_ENTITY()
            //                {
            //                    ATTACH_ID = att.ATTACH_ID,
            //                    TYPE = att.TYPE,
            //                    REF_ID = att.REF_ID,
            //                    FILE_NAME_OLD = fileDetail.FILE_NAME_OLD + "|" + fileOld,
            //                    FILE_NAME_NEW = fileDetail.FILE_NAME_NEW + "|" + att.FILE_NAME_NEW,
            //                    PATH_OLD = fileDetail.PATH_OLD + "|" + att.PATH_OLD,
            //                    PATH_NEW = fileDetail.PATH_NEW + "|" + att.PATH_NEW,
            //                    FILE_SIZE = fileDetail.FILE_SIZE + att.FILE_SIZE,
            //                    FILE_TYPE = fileDetail.FILE_TYPE + "|" + att.FILE_TYPE,
            //                    ATTACH_DT = DateTime.Now,
            //                    EMP_ID = GetCurrentUserName(),
            //                    INDEX = att.INDEX,
            //                    NOTES = att.NOTES
            //                };
            //            }
            //            fileDetail.FILE_NAME_OLD = !fileDetail.FILE_NAME_OLD.IsNullOrEmpty() ? fileDetail.FILE_NAME_OLD.Substring(1, fileDetail.FILE_NAME_OLD.Length - 1) : "";
            //            fileDetail.FILE_NAME_NEW = !fileDetail.FILE_NAME_NEW.IsNullOrEmpty() ? fileDetail.FILE_NAME_NEW.Substring(1, fileDetail.FILE_NAME_NEW.Length - 1) : "";
            //            fileDetail.PATH_OLD = !fileDetail.PATH_OLD.IsNullOrEmpty() ? fileDetail.PATH_OLD.Substring(1, fileDetail.PATH_OLD.Length - 1) : "";
            //            fileDetail.PATH_NEW = !fileDetail.PATH_NEW.IsNullOrEmpty() ? fileDetail.PATH_NEW.Substring(1, fileDetail.PATH_NEW.Length - 1) : "";
            //            fileDetail.FILE_TYPE = !fileDetail.FILE_TYPE.IsNullOrEmpty() ? fileDetail.FILE_TYPE.Substring(1, fileDetail.FILE_TYPE.Length - 1) : "";

            //            fileDetail.REF_MASTER = masterId;
            //            fileChilds.Add(fileDetail);
            //        }

            //        attachFileModel.FILE_NAME_OLD = !attachFileModel.FILE_NAME_OLD.IsNullOrEmpty() ? attachFileModel.FILE_NAME_OLD.Substring(1, attachFileModel.FILE_NAME_OLD.Length - 1) : "";

            //        attachFileModel.FILE_NAME_NEW = !attachFileModel.FILE_NAME_NEW.IsNullOrEmpty() ? attachFileModel.FILE_NAME_NEW.Substring(1, attachFileModel.FILE_NAME_NEW.Length - 1) : "";

            //        attachFileModel.PATH_OLD = !attachFileModel.PATH_OLD.IsNullOrEmpty() ? attachFileModel.PATH_OLD.Substring(1, attachFileModel.PATH_OLD.Length - 1) : "";
            //        attachFileModel.PATH_NEW = !attachFileModel.PATH_NEW.IsNullOrEmpty() ? attachFileModel.PATH_NEW.Substring(1, attachFileModel.PATH_NEW.Length - 1) : "";
            //        attachFileModel.FILE_TYPE = !attachFileModel.FILE_TYPE.IsNullOrEmpty() ? attachFileModel.FILE_TYPE.Substring(1, attachFileModel.FILE_TYPE.Length - 1) : "";
            //        attachFileModel.REF_MASTER = masterId;

            //        attachFileModel.AttachDetail = global::Core.gAMSPro.CoreModule.Utils.XmlHelper.ToXmlFromList(fileChilds);
            //    }
            //}
            //else
            //{

            //    if (childs != null && idLists.Count == childs.Count)
            //    {
            //        var fileChilds = new List<CM_ATTACH_FILE_ENTITY>();

            //        for (var i = 0; i < childs.Count; i++)
            //        {
            //            var x = childs[i];
            //            childs[i].FILE_ATTACHMENT = string.Join("|", (childs[i].FILE_ATTACHMENT ?? "").Split("|").Select(a => a.Trim()));
            //            var att = CreateAttachFileEntity(attachFile.ATTACH_ID, x.TYPE, idLists[i], x.FILE_ATTACHMENT, x.FILE_ATTACHMENT_OLD);
            //            att.REF_MASTER = masterId;
            //            fileChilds.Add(att);
            //        }

            //        attachFileModel.AttachDetail = global::Core.gAMSPro.CoreModule.Utils.XmlHelper.ToXmlFromList(fileChilds);
            //    }
            //}

            var result = (await storeProcedureProvider
            .GetDataFromStoredProcedure<InsertResult>(CoreStoreProcedureConsts.CM_ATTACH_FILE_INS, attachFileModel)).FirstOrDefault();
            return result;
        }

        protected async Task<InsertResult> CM_ATTACH_FILE_Upd_New(CM_ATTACH_FILE_ENTITY attachFile, List<CM_ATTACH_FILE_ENTITY> childs, string ids)
        {
            CM_ATTACH_FILE attachf = new CM_ATTACH_FILE();
            var fileNames = string.Join("|", GetFilesPhysics(attachFile));
            attachf.FILE_ATTACHMENT = fileNames;
            if (attachFile != null)
            {
                attachf.FILE_ATTACHMENT_OLD = attachFile.FILE_NAME_OLD;
                attachf.ATTACH_ID = attachFile.ATTACH_ID;
                attachf.INDEX = attachFile.INDEX;
                attachf.TYPE = attachFile.TYPE;
            }


            List<CM_ATTACH_FILE> cs = new List<CM_ATTACH_FILE>();
            foreach (var child in childs)
            {
                CM_ATTACH_FILE cattachf = new CM_ATTACH_FILE();
                fileNames = string.Join("|", GetFilesPhysics(child));
                cattachf.FILE_ATTACHMENT = fileNames;
                cattachf.FILE_ATTACHMENT_OLD = child.FILE_NAME_OLD;
                cattachf.ATTACH_ID = child.ATTACH_ID;
                cattachf.TYPE = child.TYPE;
                cattachf.INDEX = child.INDEX;
                cs.Add(cattachf);
            }

            return await CM_ATTACH_FILE_Upd(attachf, cs, ids);
        }

        protected async Task<InsertResult> CM_ATTACH_FILE_Upd<T>(ICM_ATTACH_FILE attachFile, List<T> childs = null, string ids = null) where T : class, ICM_ATTACH_FILE
        {
            if (ids.IsNullOrWhiteSpace())
            {
                return null;
            }

            if (attachFile.ATTACH_ID.IsNullOrWhiteSpace())
            {
                return await CM_ATTACH_FILE_Ins(attachFile, childs, ids);
            }

            var idLists = new List<string>();
            idLists = ids.Split(",").ToList();

            var masterId = idLists.First();

            idLists = idLists.Skip(1).ToList();

            CM_ATTACH_FILE_ENTITY attachFileModel = CreateAttachFileEntity(attachFile.ATTACH_ID, attachFile.TYPE, masterId, null, null);

            //if (!attachFile.FILE_ATTACHMENT.IsNullOrEmpty() ? attachFile.FILE_ATTACHMENT.Contains("|") : false || (childs != null && childs.Where(x => !x.FILE_ATTACHMENT.IsNullOrEmpty() ? x.FILE_ATTACHMENT.Contains("|") : false).FirstOrDefault() != null))
            //{
            attachFile.FILE_ATTACHMENT = string.Join("|", (attachFile.FILE_ATTACHMENT ?? "").Split("|").Select(x => x.Trim()));
            attachFile.FILE_ATTACHMENT_OLD = string.Join("|", (attachFile.FILE_ATTACHMENT_OLD ?? "").Split("|").Select(x => x.Trim()));
            List<string> listFileAttachment = attachFile.FILE_ATTACHMENT != null ? attachFile.FILE_ATTACHMENT.Split('|').ToList() : new List<string>();
            if (listFileAttachment.Count == 0)
            {
                listFileAttachment.Add("");
            }
            List<string> listFileAttachmentOld = attachFile.FILE_ATTACHMENT_OLD != null ? attachFile.FILE_ATTACHMENT_OLD.Split('|').ToList() : new List<string>();
            if (listFileAttachmentOld.Count == 0)
            {
                listFileAttachmentOld.Add("");
            }
            var m = Math.Min(listFileAttachment.Count, listFileAttachmentOld.Count);

            for (var i = 0; i < m; i++)
            {
                var item = listFileAttachment[i];
                var fileOld = listFileAttachmentOld[i];
                var NewAttachFileModel = CreateAttachFileEntity(attachFile.ATTACH_ID, attachFile.TYPE, masterId, item, listFileAttachmentOld[i]);
                attachFileModel = new CM_ATTACH_FILE_ENTITY()
                {
                    ATTACH_ID = NewAttachFileModel.ATTACH_ID,
                    TYPE = NewAttachFileModel.TYPE,
                    REF_ID = NewAttachFileModel.REF_ID,
                    FILE_NAME_OLD = attachFileModel.FILE_NAME_OLD + "|" + fileOld,
                    FILE_NAME_NEW = attachFileModel.FILE_NAME_NEW + "|" + NewAttachFileModel.FILE_NAME_NEW,
                    //PATH_OLD = attachFileModel.PATH_OLD + "|" + NewAttachFileModel.PATH_OLD,
                    PATH_NEW = attachFileModel.PATH_NEW + "|" + NewAttachFileModel.PATH_NEW,
                    FILE_SIZE = attachFileModel.FILE_SIZE ?? 0 + NewAttachFileModel.FILE_SIZE ?? 0,
                    FILE_TYPE = attachFileModel.FILE_TYPE + "|" + NewAttachFileModel.FILE_TYPE,
                    ATTACH_DT = DateTime.Now,
                    EMP_ID = GetCurrentUserName(),
                    INDEX = attachFile.INDEX,
                    NOTES = NewAttachFileModel.NOTES
                };
            }
            //foreach (var item in listFileAttachmentOld)
            //{
            //    var NewAttachFileModel = CreateAttachFileEntity(attachFile.ATTACH_ID, attachFile.TYPE, masterId, item, item);
            //    attachFileModel.FILE_NAME_OLD = attachFileModel.FILE_NAME_OLD + "|" + NewAttachFileModel.FILE_NAME_OLD;
            //    attachFileModel.PATH_OLD = attachFileModel.PATH_OLD + "|" + NewAttachFileModel.PATH_OLD;

            //}

            if (childs != null && idLists.Count == childs.Count)
            {
                var fileChilds = new List<CM_ATTACH_FILE_ENTITY>();

                for (var i = 0; i < childs.Count; i++)
                {
                    CM_ATTACH_FILE_ENTITY fileDetail = new CM_ATTACH_FILE_ENTITY();

                    childs[i].FILE_ATTACHMENT = string.Join("|", (childs[i].FILE_ATTACHMENT ?? "").Split("|").Select(x => x.Trim()));
                    childs[i].FILE_ATTACHMENT_OLD = string.Join("|", (childs[i].FILE_ATTACHMENT_OLD ?? "").Split("|").Select(x => x.Trim()));

                    List<string> lstFile = childs[i].FILE_ATTACHMENT != null ? (childs[i].FILE_ATTACHMENT ?? "").Split('|').ToList() : new List<string>();
                    List<string> lstFileOld = childs[i].FILE_ATTACHMENT_OLD != null ? (childs[i].FILE_ATTACHMENT_OLD ?? "").Split('|').ToList() : new List<string>();

                    foreach (var item in lstFile)
                    {
                        var x = childs[i];

                        var att = CreateAttachFileEntity(x.ATTACH_ID, x.TYPE, idLists[i], item, item);
                        fileDetail = new CM_ATTACH_FILE_ENTITY()
                        {
                            ATTACH_ID = att.ATTACH_ID,
                            TYPE = att.TYPE,
                            REF_ID = att.REF_ID,
                            //FILE_NAME_OLD = fileDetail.FILE_NAME_OLD + "|" + att.FILE_NAME_OLD,
                            FILE_NAME_NEW = fileDetail.FILE_NAME_NEW + "|" + att.FILE_NAME_NEW,
                            //PATH_OLD = fileDetail.PATH_OLD + "|" + att.PATH_OLD,
                            PATH_NEW = fileDetail.PATH_NEW + "|" + att.PATH_NEW,
                            FILE_SIZE = fileDetail.FILE_SIZE + att.FILE_SIZE,
                            FILE_TYPE = fileDetail.FILE_TYPE + "|" + att.FILE_TYPE,
                            ATTACH_DT = DateTime.Now,
                            EMP_ID = GetCurrentUserName(),
                            INDEX = childs[i].INDEX,
                            NOTES = att.NOTES
                        };
                    }
                    foreach (var item in lstFileOld)
                    {
                        fileDetail.FILE_NAME_OLD = fileDetail.FILE_NAME_OLD + "|" + item;

                    }
                    fileDetail.FILE_NAME_OLD = !fileDetail.FILE_NAME_OLD.IsNullOrEmpty() ? fileDetail.FILE_NAME_OLD.Substring(1, fileDetail.FILE_NAME_OLD.Length - 1) : "";
                    fileDetail.FILE_NAME_NEW = !fileDetail.FILE_NAME_NEW.IsNullOrEmpty() ? fileDetail.FILE_NAME_NEW.Substring(1, fileDetail.FILE_NAME_NEW.Length - 1) : "";
                    fileDetail.PATH_OLD = !fileDetail.PATH_OLD.IsNullOrEmpty() ? fileDetail.PATH_OLD.Substring(1, fileDetail.PATH_OLD.Length - 1) : "";
                    fileDetail.PATH_NEW = !fileDetail.PATH_NEW.IsNullOrEmpty() ? fileDetail.PATH_NEW.Substring(1, fileDetail.PATH_NEW.Length - 1) : "";
                    fileDetail.FILE_TYPE = !fileDetail.FILE_TYPE.IsNullOrEmpty() ? fileDetail.FILE_TYPE.Substring(1, fileDetail.FILE_TYPE.Length - 1) : "";

                    fileDetail.REF_MASTER = masterId;
                    fileChilds.Add(fileDetail);
                }
                attachFileModel.FILE_NAME_OLD = !attachFileModel.FILE_NAME_OLD.IsNullOrEmpty() ? attachFileModel.FILE_NAME_OLD.Substring(1, attachFileModel.FILE_NAME_OLD.Length - 1) : "";
                attachFileModel.FILE_NAME_NEW = !attachFileModel.FILE_NAME_NEW.IsNullOrEmpty() ? attachFileModel.FILE_NAME_NEW.Substring(1, attachFileModel.FILE_NAME_NEW.Length - 1) : "";
                attachFileModel.PATH_OLD = !attachFileModel.PATH_OLD.IsNullOrEmpty() ? attachFileModel.PATH_OLD.Substring(1, attachFileModel.PATH_OLD.Length - 1) : "";
                attachFileModel.PATH_NEW = !attachFileModel.PATH_NEW.IsNullOrEmpty() ? attachFileModel.PATH_NEW.Substring(1, attachFileModel.PATH_NEW.Length - 1) : "";
                attachFileModel.FILE_TYPE = !attachFileModel.FILE_TYPE.IsNullOrEmpty() ? attachFileModel.FILE_TYPE.Substring(1, attachFileModel.FILE_TYPE.Length - 1) : "";

                attachFileModel.AttachDetail = global::Core.gAMSPro.CoreModule.Utils.XmlHelper.ToXmlFromList(fileChilds);
                //    }
                //}
                //else
                //{
                //    attachFileModel = CreateAttachFileEntity(attachFile.ATTACH_ID, attachFile.TYPE, masterId, attachFile.FILE_ATTACHMENT, attachFile.FILE_ATTACHMENT_OLD);

                //    if (childs != null && idLists.Count == childs.Count)
                //    {
                //        var fileChilds = new List<CM_ATTACH_FILE_ENTITY>();

                //        for (var i = 0; i < childs.Count; i++)
                //        {
                //            var x = childs[i];
                //            var att = CreateAttachFileEntity(x.ATTACH_ID, x.TYPE, idLists[i], x.FILE_ATTACHMENT, x.FILE_ATTACHMENT_OLD);
                //            att.REF_MASTER = masterId;
                //            fileChilds.Add(att);
                //        }

                //        attachFileModel.AttachDetail = global::Core.gAMSPro.CoreModule.Utils.XmlHelper.ToXmlFromList(fileChilds);
                //    }
            }

            var result = (await storeProcedureProvider
            .GetDataFromStoredProcedure<InsertResult>(CoreStoreProcedureConsts.CM_ATTACH_FILE_UPD, attachFileModel)).FirstOrDefault();
            return result;
        }

        protected async Task LogFile(string fileName, string action, decimal fileSize, string fileType, string oldPath = "", string notes = "")
        {
            var currentUser = await GetCurrentUserAsync();
            var fileLogEntity = new CM_ATTACH_FILE_LOG_ENTITY()
            {
                PATH = fileName,
                OLD_PATH = oldPath,
                ACTION = action,
                FILE_SIZE = fileSize,
                FILE_TYPE = fileType,
                USER_NAME = currentUser.UserName,
                NOTES = notes
            };
            await storeProcedureProvider.GetDataFromStoredProcedure<CommonResult>(CoreStoreProcedureConsts.CM_ATTACH_FILE_LOG_INS, fileLogEntity);
        }

        public async Task<string> GetFunctionId(string permission)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<TL_MENU_GET_MENU_NAME_Result>(CoreStoreProcedureConsts.TL_MENU_GET_MENU_NAME, new
            {
                MENU_NAME_EL = permission
            })).FirstOrDefault()?.MENU_LINK;
        }

        protected virtual void SetAuditForInsert(IAuditDto model)
        {
            model.CREATE_DT = DateTime.Now;
            model.AUTH_STATUS = ApproveStatusConsts.NotApprove;
            if (model.RECORD_STATUS == null)
            {
                model.RECORD_STATUS = RecordStatusConsts.Active;
            }
        }

        protected virtual void SetAuditForUpdate(IAuditDto model)
        {
            model.AUTH_STATUS = ApproveStatusConsts.NotApprove;
        }

        protected virtual async Task<bool> IsApproveFunct(string pageName, string functionId = null)
        {
            var item = (await storeProcedureProvider.GetDataFromStoredProcedure<TL_MENU_IsApproveFunct_Result>(CoreStoreProcedureConsts.TL_MENU_ISAPPROVEFUNCT, new
            {
                MENU_NAME_EL = pageName,
                FUNCTION_ID = functionId
            })).FirstOrDefault();

            if (item == null)
            {
                return false;
            }

            return item.ISAPPROVE_FUNC == IsApproveFunctConsts.IsApprove;
        }

        protected virtual User GetCurrentUser()
        {
            return AsyncHelper.RunSync(GetCurrentUserAsync);
        }

        protected virtual Task<Tenant> GetCurrentTenantAsync()
        {
            using (CurrentUnitOfWork.SetTenantId(null))
            {
                return TenantManager.GetByIdAsync(AbpSession.GetTenantId());
            }
        }

        protected virtual Tenant GetCurrentTenant()
        {
            using (CurrentUnitOfWork.SetTenantId(null))
            {
                return TenantManager.GetById(AbpSession.GetTenantId());
            }
        }

        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


        protected FileDto CreateExcelPackage(string fileName, Action<ExcelPackage> creator)
        {
            var file = new FileDto(fileName, MimeTypeNames.ApplicationVndOpenxmlformatsOfficedocumentSpreadsheetmlSheet);

            using (var excelPackage = new ExcelPackage())
            {
                creator(excelPackage);
                Save(excelPackage, file);
            }

            return file;
        }

        protected void AddHeader(ExcelWorksheet sheet, params string[] headerTexts)
        {
            if (headerTexts.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < headerTexts.Length; i++)
            {
                AddHeader(sheet, i + 1, headerTexts[i]);
            }
        }

        protected void AddHeader(ExcelWorksheet sheet, int columnIndex, string headerText)
        {
            sheet.Cells[1, columnIndex].Value = headerText;
            sheet.Cells[1, columnIndex].Style.Font.Bold = true;
        }

        protected void AddObjects<T>(ExcelWorksheet sheet, int startRowIndex, IList<T> items, params Func<T, object>[] propertySelectors)
        {
            if (items.IsNullOrEmpty() || propertySelectors.IsNullOrEmpty())
            {
                return;
            }

            for (var i = 0; i < items.Count; i++)
            {
                for (var j = 0; j < propertySelectors.Length; j++)
                {
                    sheet.Cells[i + startRowIndex, j + 1].Value = propertySelectors[j](items[i]);
                }
            }
        }

        private async Task<List<ROLE_NOTIFICATION_ENTITY>> TR_ROLE_NOTIFI_ID(string poId, string type)
        {
            var lst = await storeProcedureProvider.GetDataFromStoredProcedure<ROLE_NOTIFICATION_ENTITY>("TR_ROLE_NOTIFI_ID", new
            {
                PO_ID = poId,
                TYPE = type
            });
            return lst;
        }

        protected async Task SendEmailAndNotifi(string id, string notificationMessage, string nfMessageType, string roleTifiType)
        {
            //try
            //{
            List<ROLE_NOTIFICATION_ENTITY> listEmail = await TR_ROLE_NOTIFI_ID(id, roleTifiType);

            var message = await storeProcedureProvider.GetResultValueFromStore("NF_MESSAGE_GetContent", new
            {
                TYPE = nfMessageType,
                ID = id,
            });

            string title = "";
            string messageContent = "";


            if (message != null)
            {
                title = message["TITLE"].ToString();
                messageContent = message["MESSAGECONTENT"].ToString();
            }

            List<string> emailTo = new List<string>();
            UserIdentifier[] users = new UserIdentifier[listEmail.Count];
            int index = 0;

            foreach (var item in listEmail)
            {
                if (!emailTo.Contains(item.EMAIL))
                {
                    emailTo.Add(item.EMAIL);
                }

                users[index++] = new UserIdentifier(1, item.USER_ID);
            }

            List<Task> tasks = new List<Task>();

            foreach (var to in emailTo)
            {
                Task.Run(() =>
                {
                    emailSender.Send(to, title, messageContent, true);
                });
            }

			//try
			//{
			//	await notificationPublisher.PublishAsync(
			//		title,
			//		new MessageNotificationData(notificationMessage),
			//		severity: NotificationSeverity.Success,
			//		userIds: users
			//	);
			//}
			//catch(Exception e)
			//{
			//	throw e;
			//}

			var data = new MessageNotificationData(notificationMessage);

			var userNotifications = new List<UserNotification>();

			var notificationInfo = new NotificationInfo(_guidGenerator.Create())
			{
				NotificationName = title,
				Severity = NotificationSeverity.Success,
				UserIds = users.IsNullOrEmpty() ? null : users.Select(uid => uid.ToUserIdentifierString()).JoinAsString(","),
				Data = data == null ? null : data.ToJsonString(),
				DataTypeName = data == null ? null : data.GetType().AssemblyQualifiedName
			};

			var tenantGroups = users.GroupBy(user => user.TenantId);
			foreach (var tenantGroup in tenantGroups)
			{
				using (_unitOfWorkManager.Current.SetTenantId(tenantGroup.Key))
				{
					var tenantNotificationInfo = new TenantNotificationInfo(_guidGenerator.Create(), tenantGroup.Key, notificationInfo);
					await _notificationStore.InsertTenantNotificationAsync(tenantNotificationInfo);
					await _unitOfWorkManager.Current.SaveChangesAsync(); //To get tenantNotification.Id.

					var tenantNotification = tenantNotificationInfo.ToTenantNotification();

					foreach (var user in tenantGroup)
					{
						var userNotification = new UserNotificationInfo(_guidGenerator.Create())
						{
							TenantId = tenantGroup.Key,
							UserId = user.UserId,
							TenantNotificationId = tenantNotificationInfo.Id
						};

						await _notificationStore.InsertUserNotificationAsync(userNotification);
						userNotifications.Add(userNotification.ToUserNotification(tenantNotification));
					}

					await CurrentUnitOfWork.SaveChangesAsync(); //To get Ids of the notifications
				}
			}



			//}
			//catch(Exception e)
			//{
			//    throw new UserFriendlyException("Duyệt thành công. Chưa gửi được email thông báo");
			//}
		}

        protected void Save(ExcelPackage excelPackage, FileDto file)
        {
            tempFileCacheManager.SetFile(file.FileToken, excelPackage.GetAsByteArray());
        }

        //TuNT 08/04/2021 Convert file to base64 string
        protected async Task<string> GetBase64StringAsync(string path)
        {
            try
            {
                byte[] imageArray = System.IO.File.ReadAllBytes(path);
                return Convert.ToBase64String(imageArray);

                //path = path.Replace("\\", "/");
                //using (WebClient client = new WebClient())
                //{
                //    byte[] imageArray = await client.DownloadDataTaskAsync(path);
                //    return Convert.ToBase64String(imageArray);
                //}

            }
            catch(Exception e)
            {
                return "";
            }
        }
    }
}
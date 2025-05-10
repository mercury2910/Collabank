using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.ModelHelpers;
using Core.gAMSPro;
using Core.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Consts;
using System;

namespace Collateral.gAMSPro
{
    /// <summary>
    /// Derive your application services from this class.
    /// </summary>
    public abstract class gAMSProCollateralAppServiceBase : gAMSProCoreAppServiceBase
    {
        protected virtual void SetAuditForCreateDto<T>(T model) where T : IHasCreationTime
        {
            var authStatusProperty = typeof(T).GetProperty("AuthStatus");
            var recordStatusProperty = typeof(T).GetProperty("RecordStatus");

            authStatusProperty?.SetValue(model, ApproveStatusConsts.NotApprove);

            if (recordStatusProperty != null)
            {
                var currentValue = recordStatusProperty.GetValue(model);
                if (currentValue == null)
                {
                    recordStatusProperty.SetValue(model, RecordStatusConsts.Active);
                }
            }

            model.CreationTime = DateTime.Now;
        }

        protected virtual void SetAuditForCreate<T>(T model) where T : IAuditDto
        {
            if(model.RecordStatus == null)
            {
                model.RecordStatus = RecordStatusConsts.Active;
            }
            model.AuthStatus = ApproveStatusConsts.NotApprove;
            model.CreationTime = DateTime.Now;
        }

        protected virtual void SetAuditForUpdate<T>(T model) where T : IAuditDto
        {
            if (model.AuthStatus == ApproveStatusConsts.Approve && model.RecordStatus == "1")
            {
                model.AuthStatus = ApproveStatusConsts.NotApprove;
            }
            model.LastModificationTime = DateTime.Now;
        }

        protected virtual void SetAuditForDelete<T>(T model) where T : IAuditDto
        {
            model.RecordStatus = RecordStatusConsts.Delete;
            model.LastModificationTime = DateTime.Now;
        }


        protected virtual void SetAuditForApprove<T>(T model) where T : IAuditDto
        {
            if(model.AuthStatus != ApproveStatusConsts.Approve)
            {
                model.AuthStatus = ApproveStatusConsts.Approve;
            }
            var user = GetCurrentUser();
            model.CheckerId = user.UserName;
            model.ApprovalTime = DateTime.Now;
        }
    }
}

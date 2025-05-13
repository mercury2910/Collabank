using Abp.IdentityServer4vNext;
using Abp.Zero.EntityFrameworkCore;
using collateral.gAMSPro.CoreModule.Configuration.EntityType;
using Collateral.gAMSPro.Models;
using Common.gAMSPro.CoreModule.Models;
using EntityFramework.Exceptions.SqlServer;
using global::Common.gAMSPro.Models;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Chat;
using GSOFTcore.gAMSPro.Core.Authorization.Delegation;
using GSOFTcore.gAMSPro.Editions;
using GSOFTcore.gAMSPro.Friendships;
using GSOFTcore.gAMSPro.MultiTenancy;
using GSOFTcore.gAMSPro.MultiTenancy.Accounting;
using GSOFTcore.gAMSPro.MultiTenancy.Payments;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.EntityFrameworkCore;
namespace GSOFTcore.gAMSPro.EntityFrameworkCore
{
    public class gAMSProDbContext : AbpZeroDbContext<Tenant, Role, User, gAMSProDbContext>, IAbpPersistedGrantDbContext
    //, IGAMSProCoreDbContext
    {
        //TODO Define Model here
        /* Define an IDbSet for each entity of the application */

        #region AspZeroBase

        public virtual DbSet<BinaryObject> BinaryObjects { get; set; }

        public virtual DbSet<Friendship> Friendships { get; set; }

        public virtual DbSet<ChatMessage> ChatMessages { get; set; }

        public virtual DbSet<SubscribableEdition> SubscribableEditions { get; set; }

        public virtual DbSet<SubscriptionPayment> SubscriptionPayments { get; set; }

        public virtual DbSet<Invoice> Invoices { get; set; }

        public virtual DbSet<PersistedGrantEntity> PersistedGrants { get; set; }


        public virtual DbSet<UserDelegation> UserDelegations { get; set; }
        #endregion

        #region AssMaster.gAMSPro.Core


        #endregion

        #region PlanMaster.gAMSPro.Core


        #endregion

        #region Common.gAMSPro.Core

        public virtual DbSet<CM_BRANCH> Branchs { get; set; }
        public virtual DbSet<CM_DEPARTMENT> DEPARTMENTs { get; set; }
        public virtual DbSet<SYS_CODEMASTERS> CodeMasters { get; set; }
        public virtual DbSet<SYS_PREFIX> AppPrefixs { get; set; }
        public virtual DbSet<SysError> SysErrors { get; set; }
        public virtual DbSet<CM_ALLCODE> CM_ALLCODEs { get; set; }
        public virtual DbSet<CM_REGION> CM_REGIONs { get; set; }
        public virtual DbSet<CM_AUTH_STATUS> CM_AUTH_STATUSs { get; set; }
        public virtual DbSet<CON_MASTER> CON_MASTERs { get; set; }
        public virtual DbSet<CM_EMPLOYEE> CM_EMPLOYEEs { get; set; }
        public virtual DbSet<CM_DEPT_GROUP> CM_DEPT_GROUPs { get; set; }
        public virtual DbSet<CM_SUPPLIERTYPE> CM_SUPPLIERTYPEs { get; set; }
        public virtual DbSet<CM_SUPPLIER> CM_SUPPLIERs { get; set; }
        public virtual DbSet<CM_GOODSTYPE> CM_GOODSTYPEs { get; set; }
        public virtual DbSet<CM_UNIT> CM_UNITs { get; set; }
        public virtual DbSet<CM_GOODS> CM_GOODSs { get; set; }
        public virtual DbSet<CM_DIVISION> CM_DIVISIONs { get; set; }
        public virtual DbSet<CM_INSU_COMPANY> CM_INSU_COMPANYs { get; set; }
        public virtual DbSet<CM_MODEL> CM_MODELs { get; set; }
        public virtual DbSet<CM_CAR_TYPE> CM_CAR_TYPEs { get; set; }
        public virtual DbSet<SYS_PARAMETERS> SYS_PARAMETERSs { get; set; }
        public virtual DbSet<CM_WORKFLOW> CM_WORKFLOWs { get; set; }
        public virtual DbSet<CM_WORKFLOW_HIST> CM_WORKFLOW_HISTs { get; set; }
        public virtual DbSet<CM_WORKFLOW_ASSIGN> CM_WORKFLOW_ASSIGNs { get; set; }
        public virtual DbSet<CM_WORKFLOW_DETAIL> CM_WORKFLOW_DETAILs { get; set; }
        public virtual DbSet<TL_MENU> TL_MENUs { get; set; }
        public virtual DbSet<CM_REPORT_TEMPLATE> CM_REPORT_TEMPLATEs { get; set; }
        public virtual DbSet<CM_REPORT_TEMPLATE_DETAIL> CM_REPORT_TEMPLATE_DETAILs { get; set; }
        public virtual DbSet<CM_GOODSTYPE_REAL> CM_GOODSTYPE_REALs { get; set; }

        #endregion

        #region Collateral.gAMSPro.Core

        public virtual DbSet<TSDB_REQUESTTYPE> TSDB_REQUESTTYPEs { get; set; }
        public virtual DbSet<TSDB_REQUEST> TSDB_REQUESTs { get; set; }
        public virtual DbSet<TSDB_STATUS> TSDB_STATUSs { get; set; }
        public virtual DbSet<TSDB_ACTION> TSDB_ACTIONs { get; set; }
        public virtual DbSet<TSDB_LOCATION> TSDB_LOCATIONs { get; set; }
        public virtual DbSet<TSDB_PROCESS> TSDB_PROCESSs { get; set; }
        public virtual DbSet<TSDB_PROCESS_STEP> TSDB_PROCESS_STEPs { get; set; }
        public virtual DbSet<TSDB_PROCESS_FILE> TSDB_PROCESS_FILEs { get; set; }
        public virtual DbSet<TSDB_REASON> TSDB_REASONs { get; set; }
        public virtual DbSet<TSDB_PROCESS_HISTORY> TSDB_PROCESS_HISTORIEs { get; set; }
        public virtual DbSet<TSDB_PROCESS_STEP_ACTION> TSDB_PROCESS_STEP_ACTIONs { get; set; }
        public virtual DbSet<TSDB_PROCESS_STEP_REQUESTTYPE> TSDB_PROCESS_STEP_REQUESTTYPEs { get; set; }
        public virtual DbSet<TSDB_EMPLOYEE> TSDB_EMPLOYEEs { get; set; }
        public virtual DbSet<TSDB_UNIT> TSDB_UNITs { get; set; }
        public virtual DbSet<TSDB_CLUSTER> TSDB_CLUSTERs { get; set; }
        public virtual DbSet<TSDB_UNIT_CLUSTER> TSDB_UNIT_CLUSTERs { get; set; }
        public virtual DbSet<TSDB_EMPLOYEE_CLUSTER> TSDB_EMPLOYEE_CLUSTERs { get; set; }
        public virtual DbSet<TSDB_ACTION_ROLE> TSDB_ACTION_ROLEs { get; set; }
        public virtual DbSet<TSDB_NOTIFICATION> TSDB_NOTIFICATIONs { get; set; }
        public virtual DbSet<TSDB_TIME_OFF> TSDB_TIME_OFFs { get; set; }

        #endregion

        public gAMSProDbContext(DbContextOptions<gAMSProDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(b =>
            {
                b.Property(x => x.EmailAddress).IsRequired(false);
                b.Property(x => x.Name).IsRequired(false);
                b.Property(x => x.Surname).IsRequired(false);
                b.Property(x => x.AccessFailedCount).HasDefaultValue(0);
                b.Property(x => x.IsLockoutEnabled).HasDefaultValue(false);
                b.Property(x => x.IsPhoneNumberConfirmed).HasDefaultValue(false);
                b.Property(x => x.IsTwoFactorEnabled).HasDefaultValue(false);
                b.Property(x => x.IsEmailConfirmed).HasDefaultValue(false);
                b.Property(x => x.IsActive).HasDefaultValue(false);
                b.Property(x => x.NormalizedUserName).IsRequired(false);
                b.Property(x => x.NormalizedEmailAddress).IsRequired(false);
                b.Property(x => x.ShouldChangePasswordOnNextLogin).HasDefaultValue(false);
                b.Property(x => x.SendActivationEmail).HasDefaultValue(false);
            });

            modelBuilder.Entity<BinaryObject>(b =>
            {
                b.HasIndex(e => new { e.TenantId });
            });

            modelBuilder.Entity<ChatMessage>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId, e.ReadState });
                b.HasIndex(e => new { e.TenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.TargetUserId, e.ReadState });
                b.HasIndex(e => new { e.TargetTenantId, e.UserId, e.ReadState });
            });

            modelBuilder.Entity<Friendship>(b =>
            {
                b.HasIndex(e => new { e.TenantId, e.UserId });
                b.HasIndex(e => new { e.TenantId, e.FriendUserId });
                b.HasIndex(e => new { e.FriendTenantId, e.UserId });
                b.HasIndex(e => new { e.FriendTenantId, e.FriendUserId });
            });

            modelBuilder.Entity<Tenant>(b =>
            {
                b.HasIndex(e => new { e.SubscriptionEndDateUtc });
                b.HasIndex(e => new { e.CreationTime });
            });

            modelBuilder.Entity<SubscriptionPayment>(b =>
            {
                b.HasIndex(e => new { e.Status, e.CreationTime });
                b.HasIndex(e => new { PaymentId = e.ExternalPaymentId, e.Gateway });
            });

            new RequestConfiguration().Configure(modelBuilder.Entity<TSDB_REQUEST>());
            new RequestTypeConfiguration().Configure(modelBuilder.Entity<TSDB_REQUESTTYPE>());
            new LocationConfiguration().Configure(modelBuilder.Entity<TSDB_LOCATION>());
            new ProcessStepConfiguration().Configure(modelBuilder.Entity<TSDB_PROCESS_STEP>());
            new ReasonConfiguration().Configure(modelBuilder.Entity<TSDB_REASON>());
            new StatusConfiguration().Configure(modelBuilder.Entity<TSDB_STATUS>());
            new ActionConfiguration().Configure(modelBuilder.Entity<TSDB_ACTION>());
            new ProcessConfiguration().Configure(modelBuilder.Entity<TSDB_PROCESS>());
            new ProcessHistoryConfiguration().Configure(modelBuilder.Entity<TSDB_PROCESS_HISTORY>());
            new UnitConfiguration().Configure(modelBuilder.Entity<TSDB_UNIT>());
            new ClusterConfiguration().Configure(modelBuilder.Entity<TSDB_CLUSTER>());
            new EmployeeConfiguration().Configure(modelBuilder.Entity<TSDB_EMPLOYEE>());
            new NotificationConfiguration().Configure(modelBuilder.Entity<TSDB_NOTIFICATION>());
            new TimeOffConfiguration().Configure(modelBuilder.Entity<TSDB_TIME_OFF>());

            modelBuilder.ConfigurePersistedGrantEntity();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseExceptionProcessor();
        }
    }
}

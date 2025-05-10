//using Abp.Collections.Extensions;
//using Abp.Dependency;
//using Abp.EntityFramework;
//using Abp.EntityFramework.Repositories;
//using Abp.EntityFrameworkCore;
//using Abp.EntityFrameworkCore.Configuration;
//using Abp.EntityFrameworkCore.Repositories;
//using Abp.Modules;
//using Abp.Orm;
//using Abp.Reflection;
//using Abp.Reflection.Extensions;
//using Castle.MicroKernel.Registration;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Reflection;

//namespace Common.gAMSPro.CoreModule.EfCore
//{
//    [DependsOn(
//    typeof(AbpEntityFrameworkCoreModule),
//        typeof(AbpEntityFrameworkCommonModule))]
//    public class gAMSProCommonEntityFrameworkCoreModule : AbpModule
//    {

//        public gAMSProCommonEntityFrameworkCoreModule()
//        {
//        }

//        /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
//        public bool SkipDbContextRegistration { get; set; }

//        public bool SkipDbSeed { get; set; }

//        public override void PreInitialize()
//        {
//            if (!SkipDbContextRegistration)
//            {
//                Configuration.Modules.AbpEfCore().AddDbContext<gAMSProCommonDbContext>(options =>
//                {
//                    if (options.ExistingConnection != null)
//                    {
//                        options.DbContextOptions.UseSqlServer(options.ExistingConnection);
//                    }
//                    else
//                    {
//                        options.DbContextOptions.UseSqlServer(options.ConnectionString);
//                    }
//                });
//            }
//        }

//        public override void Initialize()
//        {
//            IocManager.RegisterAssemblyByConvention(typeof(gAMSProCommonEntityFrameworkCoreModule).GetAssembly());
//        }

//        public override void PostInitialize()
//        {
//        }
//    }
//}

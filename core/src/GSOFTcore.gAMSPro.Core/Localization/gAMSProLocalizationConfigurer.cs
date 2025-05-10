using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace GSOFTcore.gAMSPro.Localization
{
    public static class gAMSProLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(
                    gAMSProConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(gAMSProLocalizationConfigurer).GetAssembly(),
                        "GSOFTcore.gAMSPro.Localization.gAMSPro"
                    )
                )
            );

            //    localizationConfiguration.Sources.Add(
            //    new DictionaryBasedLocalizationSource(
            //        gAMSProConsts.LocalizationSourceName,
            //        new XmlEmbeddedFileLocalizationDictionaryProvider(
            //            typeof(gAMSProLocalizationConfigurer).GetAssembly(),
            //            "GSOFTcore.gAMSPro.Localization.gAMSPro"
            //        )
            //    )
            //);

            //    localizationConfiguration.Sources.Extensions.Add(
            //        new LocalizationSourceExtensionInfo(
            //            gAMSProConsts.LocalizationSourceName,
            //            new XmlEmbeddedFileLocalizationDictionaryProvider(
            //                typeof(gAMSProLocalizationConfigurer).GetAssembly(),
            //                "GSOFTcore.gAMSPro.Localization.Extended"
            //            )
            //        )
            //    );
        }
    }
}
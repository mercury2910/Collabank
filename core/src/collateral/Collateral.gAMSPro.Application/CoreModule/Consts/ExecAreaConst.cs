using System.Collections.Generic;
using System.Reflection;

namespace Collateral.gAMSPro.Consts
{
    public static class ExecAreaConsts
    {
        public const string IN_PROVINCE = "Trong tỉnh";
        public const string OUT_PROVINCE = "Ngoài tỉnh";
    }

    public static class ExecAreaConstsHelper
    {
        public static List<string> GetConstantsFromExecAreaConsts()
        {
            var constants = new List<string>();
            foreach (var field in typeof(ExecAreaConsts).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
            {
                if (field.IsLiteral && !field.IsInitOnly)
                {
                    constants.Add((string)field.GetValue(null));
                }
            }
            return constants;
        }
    }
}

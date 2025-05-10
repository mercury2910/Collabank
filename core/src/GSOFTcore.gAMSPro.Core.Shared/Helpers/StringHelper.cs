namespace GSOFTcore.gAMSPro.Helpers
{
    public static class StringHelper
    {

        public static bool CompareEquals(this string s1, string s2)
        {
            return s1.Trim().ToLower().Equals(s2.Trim().ToLower());
        }

        public static bool CompareContains(this string s1, string s2)
        {
            return s1.Trim().ToLower().Contains(s2.Trim().ToLower());
        }
    }
}

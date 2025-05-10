using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using GSOFTcore.gAMSPro.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace gAMS_Collabank.Web.Services
{
    public interface IEncryptDataGS
    {
        string AppSettings(string key);
    }
    public class EncryptDataGS : IEncryptDataGS
    {
        public IConfigurationRoot Configuration { get; }

        public EncryptDataGS(IHostingEnvironment env)
        {
            Configuration = env.GetAppConfiguration();
        }


        public string ConnectionString(string key)
        {
            try
            {
                string data = System.Configuration.ConfigurationManager.ConnectionStrings[key].ConnectionString;
                data = DeEncryptTwoWay(data);
                return data;
            }
            catch (Exception ex)
            {
                return "EncryptDataGS.ConnectionString" + ex.Message;
            }
            
        }


        public string AppSettings(string key)
        {
            try
            {
                string data = Configuration[key];


                //string data = System.Web.Configuration.WebConfigurationManager.AppSettings[key];
                data = DeEncryptTwoWay(data);
                return data;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static string DeEncryptTwoWay(string cipherString)
        {
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            //System.Configuration.AppSettingsReader settingsReader = new AppSettingsReader();
            //Get your key from config file to open the lock!
            string key = "GsoftGlobal@239";
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();


            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            tdes.Clear();
            return UTF8Encoding.UTF8.GetString(resultArray);
        }


        public string DeEncrypt(string _data)
        {
            try
            {
                string data = DeEncryptTwoWay(_data);
                return data;
            }
            catch (Exception)
            {
                return "";
            }
        }
        
    }
}
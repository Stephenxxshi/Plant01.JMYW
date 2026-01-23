using System.Runtime.InteropServices;
using System.Text;
using System.Windows;

using Plant01.Frameworks.Utilities;

namespace Plant01.UI.Helpers
{
    /// <summary>
    /// 授权助手
    /// </summary>
    public static class LicensesHelper
    {
        #region 私有变量
        /// <summary>
        /// 授权信息文件路径
        /// </summary>
        private static readonly string LicenseFile = IOUtility.CombineWithBaseDirectory("license.lic");
        /// <summary>
        /// 验签的公钥
        /// </summary>
        private static readonly string publicKey = @"<RSAKeyValue><Modulus>2RY7QdqR5GLKM6A1VKveZCp8tyg4I25/Usjmgan2RIhjfDMN7Xj+dbZbh2vnnnye3NNCm5EgFzgFUnkg3rpan8874FNHQq9hvIGi15qTxdZQoVWlztT+6JObSU3cOlkjJRkA0e+zY4t/mc4lQfoyUv1S4EN/o1Jc03A2Ik1JrRgytswJ5GZDpydaZR9sMporTrFQPTKFlyJQ3GLij3T/9IE6q3HF6Xuv4ngCgtxxoEByMlqO9n4drbZ4heD0M7dwXrYEzPqq7F5MI9gri9qI/KxTrMsn7Wiv7Boway25BVCFxAc94Wpv1EI9U24X+VvnQsL5/rPhlZ2SNpt0f/elyw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        #endregion

        #region 获取机器识别码
        /// <summary>
        /// 获取机器识别码
        /// </summary>
        /// <returns></returns>
        public static string SerialNumber
        {
            get
            {
                var guid = Application.ResourceAssembly.CustomAttributes
                                         .Where(m => m.AttributeType == typeof(GuidAttribute))
                                         .SelectMany(m => m.ConstructorArguments).FirstOrDefault().Value?.ToString() ?? string.Empty;

                var identities = new List<string>
                {
                    HardwareHelper.BIOS,
                    HardwareHelper.CPU,
                    // HardwareUtility.MAC,
                    HardwareHelper.BaseBoard,
                    guid
                };
                var serialNumber = string.Join("|", identities);
                serialNumber = SecurityUtility.HMACs.MD5(serialNumber);
                return serialNumber;
            }
        }
        #endregion

        #region 判断是否授权
        /// <summary>
        /// 判断是否授权
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> IsAuthorized()
        {
            // 判断授权文件是否存在
            if (!IOUtility.FileExists(LicenseFile))
            {
                return false;
            }

            var licenses = await IOUtility.ReadAllTextAsync(LicenseFile);
            if (string.IsNullOrWhiteSpace(licenses))
            {
                return false;
            }
            try
            {
                // 验证授权码的有效性
                var waitSignatureBytes = Encoding.UTF8.GetBytes(SerialNumber);
                var signatureBytes = Convert.FromBase64String(licenses);
                return SecurityUtility.RSAs.VerifyData(waitSignatureBytes, signatureBytes, publicKey);
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}

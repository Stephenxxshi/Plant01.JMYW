using System.Management;

namespace Plant01.UI.Helpers
{
    /// <summary>
    /// 硬件信息
    /// </summary>
    public static class HardwareHelper
    {
        #region 获取 WMI 标识
        /// <summary>
        /// 获取 WMI 标识
        /// </summary>
        /// <param name="path"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        private static string GetWMIIdentity(string path, string property)
        {
            string serialNumber = string.Empty;
            try
            {
                var myClass = new ManagementClass(path);
                using var instances = myClass.GetInstances();
                foreach (ManagementObject obj in instances.Cast<ManagementObject>())
                {
                    serialNumber = obj.GetPropertyValue(property)?.ToString() ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(serialNumber))
                    {
                        break;
                    }
                }
            }
            catch
            {
                ;
            }
            return serialNumber;
        }

        /// <summary>
        /// 获取 WMI 标识
        /// </summary>
        /// <param name="path"></param>
        /// <param name="propertys"></param>
        /// <returns></returns>
        private static string GetWMIIdentity(string path, params string[] propertys)
        {
            List<string> list = [];
            foreach (var property in propertys)
            {
                var iden = GetWMIIdentity(path, property);
                if (!string.IsNullOrWhiteSpace(iden))
                {
                    list.Add(iden);
                }
            }
            return string.Join("#", list);
        }
        #endregion

        public static string BIOS => GetWMIIdentity("Win32_BIOS", "SerialNumber");
        public static string CPU => GetWMIIdentity("Win32_Processor", "ProcessorId");
        public static string HDD => GetWMIIdentity("Win32_DiskDrive", "SerialNumber", "Model");
        public static string GPU => GetWMIIdentity("Win32_VideoController", "DeviceID");
        public static string MAC => GetWMIIdentity("Win32_NetworkAdapterConfiguration", "MACAddress");
        public static string OS => GetWMIIdentity("Win32_OperatingSystem", "SerialNumber");
        public static string SCSI => GetWMIIdentity("Win32_SCSIController", "DeviceID");
        public static string BaseBoard => GetWMIIdentity("Win32_BaseBoard", "SerialNumber", "PartNumber");
        public static bool IsServer => HDD.Contains("SCSI");
    }
}
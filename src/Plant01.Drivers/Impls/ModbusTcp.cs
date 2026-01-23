using HslCommunication.Core;
using HslCommunication.ModBus;

namespace Plant01.Drivers.Impls
{
    public class ModbusTcp : DeviceBase<ModbusTcpNet>
    {
        /// <summary>
        /// ModbusTcp
        /// </summary>
        /// <param name="ipAddr">IP</param>
        /// <param name="port">端口</param>
        public ModbusTcp(string ipAddr, ushort port) : base(new ModbusTcpNet())
        {
            Device.IpAddress = ipAddr;
            Device.Port = port;
            Device.IsStringReverse = true;
            Device.DataFormat = DataFormat.CDAB;

            Device.ConnectTimeOut = 1000;
            Device.ReceiveTimeOut = 1000;
        }
    }
}

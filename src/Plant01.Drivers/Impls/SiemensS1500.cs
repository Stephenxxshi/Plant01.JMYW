using HslCommunication.Profinet.Siemens;

namespace Plant01.Drivers.Impls
{
    /// <summary>
    /// 西门子S7-S1500
    /// </summary>
    public class SiemensS1500 : DeviceBase<SiemensS7Net>
    {
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="ipAddr"></param>
        /// <param name="port"></param>
        public SiemensS1500(string ipAddr, ushort port) : base(new SiemensS7Net(SiemensPLCS.S1500))
        {
            Device.IpAddress = ipAddr;
            Device.Port = port;

            Device.ConnectTimeOut = 1000;
            Device.ReceiveTimeOut = 1000;
        }
    }
}

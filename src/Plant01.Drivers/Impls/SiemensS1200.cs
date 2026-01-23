using HslCommunication.Profinet.Siemens;

namespace Plant01.Drivers.Impls
{
    /// <summary>
    /// 西门子S7-S1200
    /// </summary>
    public class SiemensS1200 : DeviceBase<SiemensS7Net>
    {
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="ipAddr">IP地址</param>
        /// <param name="port">端口号</param>
        public SiemensS1200(string ipAddr, int port)
            : base(new SiemensS7Net(SiemensPLCS.S1200))
        {
            //Device.ConnectTimeOut = 1000;
            //Device.ReceiveTimeOut = 1000;

            Device.IpAddress = ipAddr;
            Device.Port = port;
        }
    }
}

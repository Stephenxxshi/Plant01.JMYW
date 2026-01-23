using Plant01.Frameworks.Components;

namespace Plant01.Drivers
{
    /// <summary>
    /// 公用实体
    /// </summary>
    public class DeviceDataBase : NotifyPropertyChanged
    {
        #region 设备识别符
        private string udid = string.Empty;
        /// <summary>
        /// 设备识别符
        /// </summary>
        public string UDID
        {
            get => udid;
            set => SetProperty(ref udid, value);
        }
        #endregion

        #region 已连接
        private bool isConnected = false;
        /// <summary>
        /// 已连接
        /// </summary>
        public bool IsConnected
        {
            get => isConnected;
            set => SetProperty(ref isConnected, value);
        }
        #endregion

        #region 心跳值
        private ushort heartBeat;
        /// <summary>
        /// 心跳值
        /// </summary>
        public ushort HeartBeat
        {
            get => heartBeat;
            set => SetProperty(ref heartBeat, value);
        }
        #endregion

        #region 是否就绪
        private bool isReady;
        /// <summary>
        /// 是否就绪
        /// </summary>
        public bool IsReady
        {
            get => isReady;
            set => SetProperty(ref isReady, value);
        }
        #endregion

        #region 更新时间
        private DateTime updatedAt = DateTime.Now;
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt
        {
            get => updatedAt;
            set => SetProperty(ref updatedAt, value);
        }
        #endregion
    }
}

using Plant01.Drivers;
using Plant01.Models.Enum;

namespace Plant01.WCS.Cores.Drivers.Data
{
    public class StackerData : DeviceDataBase
    {
        #region 运行模式
        private RunningModeEnum runningMode;
        /// <summary>
        /// 运行模式
        /// </summary>
        public RunningModeEnum RunningMode
        {
            get => runningMode;
            set => SetProperty(ref runningMode, value);
        }
        #endregion

        #region 分流扫码
        private bool isScanned;
        /// <summary>
        /// 分流扫码
        /// </summary>
        public bool IsScanned
        {
            get => isScanned;
            set => SetProperty(ref isScanned, value);
        }
        #endregion

        #region 分流处料框码
        private string scannedCode;
        /// <summary>
        /// 分流处料框码
        /// </summary>
        public string ScannedCode
        {
            get => scannedCode;
            set => SetProperty(ref scannedCode, value);
        }
        #endregion

        #region L1线扫码
        private bool isL1Scanned;
        /// <summary>
        /// L1线扫码
        /// </summary>
        public bool IsL1Scanned
        {
            get => isL1Scanned;
            set => SetProperty(ref isL1Scanned, value);
        }
        #endregion

        #region L1料框码
        private string l1Code;
        /// <summary>
        /// L1料框码
        /// </summary>
        public string L1Code
        {
            get => l1Code;
            set => SetProperty(ref l1Code, value);
        }
        #endregion

        #region L2线扫码
        private bool isL2Scanned;
        /// <summary>
        /// L2线扫码
        /// </summary>
        public bool IsL2Scanned
        {
            get => isL2Scanned;
            set => SetProperty(ref isL2Scanned, value);
        }
        #endregion

        #region L2料框码
        private string l2Code;
        /// <summary>
        /// L2料框码
        /// </summary>
        public string L2Code
        {
            get => l2Code;
            set => SetProperty(ref l2Code, value);
        }
        #endregion

        #region L1线请求出站
        private bool isL1Delivery;
        /// <summary>
        /// L1线请求出站
        /// </summary>
        public bool IsL1Delivery
        {
            get => isL1Delivery;
            set => SetProperty(ref isL1Delivery, value);
        }
        #endregion

        #region L2线请求出站
        private bool isL2Delivery;
        /// <summary>
        /// L2线请求出站
        /// </summary>
        public bool IsL2Delivery
        {
            get => isL2Delivery;
            set => SetProperty(ref isL2Delivery, value);
        }
        #endregion

        #region L1线托盘码
        private string l1ContainerCode;
        /// <summary>
        /// L1线托盘码
        /// </summary>
        public string L1ContainerCode
        {
            get => l1ContainerCode;
            set => SetProperty(ref l1ContainerCode, value);
        }
        #endregion

        #region L2线托盘码
        private string l2ContainerCode;
        /// <summary>
        /// L2线托盘码
        /// </summary>
        public string L2ContainerCode
        {
            get => l2ContainerCode;
            set => SetProperty(ref l2ContainerCode, value);
        }
        #endregion

        #region L1线托盘扫码
        private bool isL1ContainerScanned;
        /// <summary>
        /// L1线托盘扫码
        /// </summary>
        public bool IsL1ContainerScanned
        {
            get => isL1ContainerScanned;
            set => SetProperty(ref isL1ContainerScanned, value);
        }
        #endregion

        #region L2线托盘扫码
        private bool isL2ContainerScanned;
        /// <summary>
        /// L2线托盘扫码
        /// </summary>
        public bool IsL2ContainerScanned
        {
            get => isL2ContainerScanned;
            set => SetProperty(ref isL2ContainerScanned, value);
        }
        #endregion
    }
}

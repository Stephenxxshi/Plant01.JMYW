using Plant01.Drivers;
using Plant01.Models.Enum;

namespace Plant01.WCS.Cores.Drivers.Data
{
    /// <summary>
    /// 设备
    /// </summary>
    public class GripperData : DeviceDataBase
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

        #region X20扫码成功
        private bool x20ScanSuccess;
        /// <summary>
        /// X20扫码成功
        /// </summary>
        public bool X20ScanSuccess
        {
            get => x20ScanSuccess;
            set => SetProperty(ref x20ScanSuccess, value);
        }
        #endregion

        #region X20条码信息
        private string x20Code = string.Empty;
        /// <summary>
        /// X20条码信息
        /// </summary>
        public string X20Code
        {
            get => x20Code;
            set => SetProperty(ref x20Code, value);
        }
        #endregion

        #region X24扫码成功
        private bool x24ScanSuccess;
        /// <summary>
        /// X24扫码成功
        /// </summary>
        public bool X24ScanSuccess
        {
            get => x24ScanSuccess;
            set => SetProperty(ref x24ScanSuccess, value);
        }
        #endregion

        #region X24条码信息
        private string x24Code = string.Empty;
        /// <summary>
        /// X24条码信息
        /// </summary>
        public string X24Code
        {
            get => x24Code;
            set => SetProperty(ref x24Code, value);
        }
        #endregion

        #region X09扫码成功
        private bool x09ScanSuccess;
        /// <summary>
        /// X09扫码成功
        /// </summary>
        public bool X09ScanSuccess
        {
            get => x09ScanSuccess;
            set => SetProperty(ref x09ScanSuccess, value);
        }
        #endregion

        #region X09条码信息
        private string x09Code = string.Empty;
        /// <summary>
        /// X09条码信息
        /// </summary>
        public string X09Code
        {
            get => x09Code;
            set => SetProperty(ref x09Code, value);
        }
        #endregion

        #region 抓取段
        private short grabbedSegment;
        /// <summary>
        /// 抓取段  68
        /// </summary>
        public short GrabbedSegment
        {
            get => grabbedSegment;
            set => SetProperty(ref grabbedSegment, value);
        }
        #endregion

        #region 抓取段索引
        private bool[] grabbedArray;
        /// <summary>
        /// 抓取信息 70 截取0-15（4位二进制）
        /// </summary>
        public bool[] GrabbedArray
        {
            get => grabbedArray;
            set
            {
                if (grabbedArray != null && value != null && Enumerable.SequenceEqual(grabbedArray, value))
                {
                    return;
                }
                SetProperty(ref grabbedArray, value);
            }
        }
        #endregion

        #region 抓取信息对比
        private short grabbedComparison;
        /// <summary>
        /// 抓取信息对比
        /// 1 - 对比成功（WCS清除对应的位置信息）
        /// 2 - 对比失败（此时设备报警停止，由人工处理）
        /// </summary>
        public short GrabbedComparison
        {
            get => grabbedComparison;
            set => SetProperty(ref grabbedComparison, value);
        }
        #endregion

        #region  放置目的地
        private short putDestination;
        /// <summary>
        /// 放置目的地
        /// 1 - 码垛位
        /// 2 - 中转台
        /// </summary>
        public short PutDestination
        {
            get => putDestination;
            set => SetProperty(ref putDestination, value);
        }
        #endregion

        #region 放置托盘段
        private short putSegment;
        /// <summary>
        /// 放置托盘段（一共放48个电芯，四个一组分成12个位置）
        /// </summary>
        public short PutSegment
        {
            get => putSegment;
            set => SetProperty(ref putSegment, value);
        }
        #endregion

        #region 放置中转台段开始
        private short transferSegmentStart;
        /// <summary>
        /// 放置中转台段开始
        /// </summary>
        public short TransferSegmentStart
        {
            get => transferSegmentStart;
            set => SetProperty(ref transferSegmentStart, value);
        }
        #endregion

        #region 放置中转台段结束
        private short transferSegmentEnd;
        /// <summary>
        /// 放置中转台段结束
        /// </summary>
        public short TransferSegmentEnd
        {
            get => transferSegmentEnd;
            set => SetProperty(ref transferSegmentEnd, value);
        }
        #endregion

        #region 放置完成
        private bool isPutCompleted;
        /// <summary>
        /// 放置完成
        /// 1 - 等待WCS确认后，清零，随后机器人继续下一个抓取动作
        /// </summary>
        public bool IsPutCompleted
        {
            get => isPutCompleted;
            set => SetProperty(ref isPutCompleted, value);
        }
        #endregion

        #region 出站请求
        private bool isDelivery;
        /// <summary>
        /// 出站请求
        /// </summary>
        public bool IsDelivery
        {
            get => isDelivery;
            set => SetProperty(ref isDelivery, value);
        }
        #endregion

        #region  失败报警
        private short failureAlarm;
        /// <summary>
        /// 失败报警
        /// 1 - 放置动作途中电芯掉落
        /// 2 - 放置过程中触发过压检查
        /// </summary>
        public short FailureAlarm
        {
            get => failureAlarm;
            set => SetProperty(ref failureAlarm, value);
        }
        #endregion

        #region 中转台报警
        private short transferAlarm;
        /// <summary>
        /// 中转台报警
        /// 1 - 中转台电芯位置存在空缺
        /// </summary>
        public short TransferAlarm
        {
            get => transferAlarm;
            set => SetProperty(ref transferAlarm, value);
        }
        #endregion
    }
}

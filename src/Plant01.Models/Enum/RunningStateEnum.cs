using System.ComponentModel;

namespace Plant01.Models.Enum
{
    /// <summary>
    /// 运行状态
    /// </summary>
    public enum RunningStateEnum
    {
        /// <summary>
        /// NA
        /// </summary>
        [Description("N/A")]
        NA,
        /// <summary>
        /// 空闲
        /// </summary>
        [Description("空闲")]
        Idle,
        /// <summary>
        /// 运行
        /// </summary>
        [Description("运行")]
        Executing,
        /// <summary>
        /// 充电
        /// </summary>
        [Description("充电")]
        Charging,
        /// <summary>
        /// 故障
        /// </summary>
        [Description("故障")]
        Faulting,
        /// <summary>
        /// 禁用
        /// </summary>
        [Description("禁用")]
        Disabled,
        /// <summary>
        /// 离线
        /// </summary>
        [Description("离线")]
        Offline
    }
}

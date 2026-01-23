using System.ComponentModel;

namespace Plant01.Models.Enum
{
    /// <summary>
    /// 运行模式
    /// </summary>
    public enum RunningModeEnum
    {
        /// <summary>
        /// NA
        /// </summary>
        [Description("N/A")]
        NA,
        /// <summary>
        /// 关机
        /// </summary>
        [Description("关机")]
        Shutdown,
        /// <summary>
        /// 在线
        /// </summary>
        [Description("在线")]
        Online,
        /// <summary>
        /// 自动
        /// </summary>
        [Description("自动")]
        Automatic,
        /// <summary>
        /// 手动
        /// </summary>
        [Description("手动")]
        Manual,
        /// <summary>
        /// 维护
        /// </summary>
        [Description("维护")]
        Maintenance
    }
}

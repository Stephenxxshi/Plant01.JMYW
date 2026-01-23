using System.ComponentModel;

namespace Plant01.Models.Enum
{
    /// <summary>
    /// 任务状态
    /// </summary>
    public enum TaskStatusEnum : short
    {
        /// <summary>
        /// 已生成
        /// </summary>
        [Description("已生成")]
        Waiting,
        /// <summary>
        /// 已分配
        /// </summary>
        [Description("已分配")]
        Dispatching,
        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        Executing,
        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Finished,
        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Canceled,
        /// <summary>
        /// 已失败
        /// </summary>
        [Description("已失败")]
        Failed
    }
}

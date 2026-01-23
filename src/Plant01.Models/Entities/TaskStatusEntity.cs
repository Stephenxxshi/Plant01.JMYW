using Plant01.Models.Enum;

namespace Plant01.Models.Entities
{
    /// <summary>
    /// 任务状态
    /// </summary>
    public class TaskStatusEntity
    {
        /// <summary>
        /// 任务号
        /// </summary>
        public long TaskNo { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public TaskStatusEnum Status { get; set; }
    }
}

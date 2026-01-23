namespace Plant01.Models
{
    /// <summary>
    /// 分页输入
    /// </summary>
    public class PageRequest : Request
    {
        /// <summary>
        /// 当前页标
        /// </summary>
        public int Page { get; set; } = 1;
        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 30;
        /// <summary>
        /// 偏移量
        /// </summary>
        public int Offset => (Page - 1) * PageSize;
    }
}

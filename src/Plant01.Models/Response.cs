namespace Plant01.Models
{
    /// <summary>
    /// 公用输出
    /// </summary>
    public class Response
    {
        /// <summary>
        /// 成功
        /// </summary>
        public bool IsSuccess { get; protected set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Message { get; protected set; }
        /// <summary>
        /// 成功
        /// </summary>
        /// <returns></returns>
        public static Response ToSuccess()
        {
            return new Response { IsSuccess = true, Message = "成功" };
        }
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static Response ToFail(string message)
        {
            return new Response { IsSuccess = false, Message = message };
        }
    }

    /// <summary>
    /// 公用输出
    /// </summary>
    public class Response<TClass> : Response where TClass : class
    {
        /// <summary>
        /// 数量
        /// </summary>
        public long? TotalCount { get; protected set; }
        /// <summary>
        /// 数据
        /// </summary>
        public TClass Data { get; protected set; }
        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Response<TClass> ToSuccess(TClass data)
        {
            return new() { IsSuccess = true, Message = "成功", Data = data };
        }
        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Response<TClass> ToSuccess(TClass data, long totalCount)
        {
            return new() { IsSuccess = true, Message = "成功", TotalCount = totalCount, Data = data };
        }
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static new Response<TClass> ToFail(string message)
        {
            return new() { IsSuccess = false, Message = message };
        }
    }
}
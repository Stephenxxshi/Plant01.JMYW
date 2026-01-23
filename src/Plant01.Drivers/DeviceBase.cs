using HslCommunication;
using HslCommunication.Core.Device;

using Plant01.Models;

namespace Plant01.Drivers
{
    /// <summary>
    /// 协议基类
    /// </summary>
    /// <typeparam name="TDevice"></typeparam>
    /// <remarks>
    /// 构造
    /// </remarks>
    /// <param name="device"></param>
    public class DeviceBase<TDevice>(TDevice device) where TDevice : DeviceCommunication
    {
        /// <summary>
        /// 通讯协议
        /// </summary>
        protected TDevice Device { get; } = device;
        /// <summary>
        /// 数据转换器
        /// </summary>
        public TransformBase Transform { get; } = new TransformBase(device.ByteTransform);

        #region 授权
        /// <summary>
        /// 授权
        /// </summary>
        static DeviceBase()
        {
            Authorization.SetAuthorizationCode("86f7865c-4218-43f0-8224-8a037e2c0973");
        }
        #endregion

        #region 连接
        /// <summary>
        /// 连接
        /// </summary>
        /// <returns></returns>
        protected async Task<Response> ConnectAsync()
        {
            var result = await Device.CommunicationPipe.OpenCommunicationAsync();
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 断开
        /// <summary>
        /// 断开
        /// </summary>
        /// <returns></returns>
        protected async Task<Response> DisconnectAsync()
        {
            var result = await Device.CommunicationPipe.CloseCommunicationAsync();
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 读取
        /// <summary>
        /// 读取
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="length">长度</param>
        /// <returns></returns>
        protected async Task<Response<byte[]>> ReadAsync(string address, ushort length)
        {
            var result = await Device.ReadAsync(address, length);
            if (result.IsSuccess)
            {
                return Response<byte[]>.ToSuccess(result.Content);
            }
            if (result.ErrorCode < 0)
            {
                return Response<byte[]>.ToFail("设备断线");
            }
            return Response<byte[]>.ToFail(result.Message);
        }
        #endregion

        #region 写入
        /// <summary>
        /// 写入
        /// </summary>
        /// <typeparam name="TValue">数据类型</typeparam>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        private async Task<Response> WriteAsync<TValue>(string address, TValue value)
        {
            OperateResult? result;
            if (value is byte @byte)
            {
                result = await Device.WriteAsync(address, @byte);
            }
            else if (value is byte[] @bytes)
            {
                result = await Device.WriteAsync(address, @bytes);
            }
            else if (value is bool @bool)
            {
                result = await Device.WriteAsync(address, @bool);
            }
            else if (value is bool[] @boolArray)
            {
                result = await Device.WriteAsync(address, @boolArray);
            }
            else if (value is short @short)
            {
                result = await Device.WriteAsync(address, @short);
            }
            else if (value is ushort @ushort)
            {
                result = await Device.WriteAsync(address, @ushort);
            }
            else if (value is ushort[] @ushortArray)
            {
                result = await Device.WriteAsync(address, @ushortArray);
            }
            else if (value is int @int)
            {
                result = await Device.WriteAsync(address, @int);
            }
            else if (value is uint @uint)
            {
                result = await Device.WriteAsync(address, @uint);
            }
            else if (value is string @string)
            {
                result = await Device.WriteAsync(address, @string);
            }
            else
            {
                return Response.ToFail($"不支持写入的数据类型[{typeof(TValue).Name}]");
            }

            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            if (result.ErrorCode < 0)
            {
                return Response.ToFail("设备断线");
            }
            return Response.ToFail(result.Message);
        }
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteByteAsync(string address, byte value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteBytesAsync(string address, byte[] value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteBooleanAsync(string address, bool value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteBooleanAsync(string address, bool[] value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteInt16Async(string address, short value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteInt16Async(string address, short[] value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteUInt16Async(string address, ushort value) => await WriteAsync(address, value);
        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="address">地址</param>
        /// <param name="value">值</param>
        /// <returns></returns>
        protected async Task<Response> WriteUInt16Async(string address, ushort[] value) => await WriteAsync(address, value);

        /// <summary>
        /// 写入字符串
        /// </summary>
        /// <param name="address"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected async Task<Response> WriteStringAsync(string address, string value) => await WriteAsync(address, value.Trim());
        #endregion
    }
}
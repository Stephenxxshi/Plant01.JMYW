using Plant01.Drivers.Impls;
using Plant01.Frameworks.Extensions;
using Plant01.Models;
using Plant01.Models.Enum;
using Plant01.WCS.Cores.Drivers.Data;

namespace Plant01.WCS.Cores.Drivers
{
    public class Yaskawa(string udid, string ipAddr, ushort port)
        : SiemensS1200(ipAddr, port)
    {
        public GripperData Data { get; } = new() { UDID = udid };

        #region 数据读取
        /// <summary>
        /// 数据读取
        /// </summary>
        /// <returns></returns>
        internal async Task<Response> ReadAsync()
        {
            if (!Data.IsConnected)
            {
                return Response.ToFail($"[ {Data.UDID} ] 未连接");
            }

            var result = await ReadAsync("DB80.0", 90);
            if (result.IsSuccess)
            {
                var bytes = result.Data;

                Data.HeartBeat = Transform.ToByte(bytes, 0);
                Data.RunningMode = Transform.ToByte(bytes, 1) == 1 ? RunningModeEnum.Automatic : RunningModeEnum.Manual;
                Data.X20ScanSuccess = Transform.ToInt16(bytes, 2) == 1;
                Data.X24ScanSuccess = Transform.ToInt16(bytes, 4) == 1;
                Data.X09ScanSuccess = Transform.ToInt16(bytes, 6) == 1;
                Data.X20Code = Transform.ToString(bytes, 8, 20);
                Data.X24Code = Transform.ToString(bytes, 28, 20);
                Data.X09Code = Transform.ToString(bytes, 48, 20);
                Data.GrabbedSegment = Transform.ToInt16(bytes, 68);
                Data.GrabbedArray = [.. Transform.ToInt16(bytes, 70).Int16ToBooleanArray().Take(4)];
                Data.GrabbedComparison = Transform.ToInt16(bytes, 72);
                Data.PutDestination = Transform.ToInt16(bytes, 74);
                Data.PutSegment = Transform.ToInt16(bytes, 76);
                Data.TransferSegmentStart = Transform.ToInt16(bytes, 78);
                Data.TransferSegmentEnd = Transform.ToInt16(bytes, 80);
                Data.IsPutCompleted = Transform.ToInt16(bytes, 82) == 1;
                Data.FailureAlarm = Transform.ToInt16(bytes, 84);
                Data.IsDelivery = Transform.ToInt16(bytes, 86) == 1;
                Data.TransferAlarm = Transform.ToInt16(bytes, 88);

                Data.IsReady = Data.IsConnected == true && Data.RunningMode == RunningModeEnum.Automatic;

                Data.UpdatedAt = DateTime.Now;

                return Response.ToSuccess();
            }
            else
            {
                return Response.ToFail(result.Message);
            }
        }
        #endregion

        #region 写入心跳
        /// <summary>
        /// 心跳计数
        /// </summary>
        private ushort heartBeatCounter = 1;
        /// <summary>
        /// 写入心跳
        /// </summary>
        /// <param name="address">心跳地址块</param>
        /// <param name="maxCounter">心跳最大计数</param>
        /// <returns></returns>
        internal async Task<Response> WriteHeartBeatAsync()
        {
            var result = await WriteUInt16Async("DB81.0", heartBeatCounter++);
            if (!result.IsSuccess)
            {
                Data.IsConnected = false;
                return Response.ToFail(result.Message);
            }
            if (heartBeatCounter >= ushort.MaxValue)
            {
                heartBeatCounter = 1;
            }
            Data.IsConnected = true;
            return Response.ToSuccess();
        }
        #endregion

        #region 写入X20请求电池信息成功
        /// <summary>
        /// 写入X20请求电池信息成功
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX20SuccessAsync()
        {
            var result = await WriteInt16Async("DB81.2", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X20请求电芯信息失败
        /// <summary>
        /// 写入X20请求电芯信息失败
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX20FailureAsync()
        {
            var result = await WriteInt16Async("DB81.40", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X20电池位置信息
        /// <summary>
        /// 写入X20电池位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX20BatteryPosAsync(byte[] batteryPos)
        {
            var result = await WriteBytesAsync("DB81.8", batteryPos);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X24请求电池信息成功
        /// <summary>
        /// 写入X24请求电池信息成功
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX24SuccessAsync()
        {
            var result = await WriteInt16Async("DB81.4", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X24请求电芯信息失败
        /// <summary>
        /// 写入X24请求电芯信息失败
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX24FailureAsync()
        {
            var result = await WriteInt16Async("DB81.42", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X24电池位置信息
        /// <summary>
        /// 写入X24电池位置信息
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX24BatteryPosAsync(byte[] batteryPos)
        {
            var result = await WriteBytesAsync("DB81.22", batteryPos);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X09请求组盘成功
        /// <summary>
        /// 写入X09请求组盘成功
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX09SuccessAsync()
        {
            var result = await WriteInt16Async("DB81.38", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入X09扫码确认
        /// <summary>
        /// 写入X09扫码确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteX09CodeConfirmAsync()
        {
            var result = await WriteInt16Async("DB81.6", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入放置完成确认
        /// <summary>
        /// 写入放置完成确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteGrabCompletedAsync()
        {
            var result = await WriteInt16Async("DB81.36", 1);
            if (result.IsSuccess)
            {
                Instances.Logs.Add($"放置完成确认");
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion
    }
}

using Plant01.Drivers.Impls;
using Plant01.Models;
using Plant01.Models.Enum;
using Plant01.WCS.Cores.Drivers.Data;

namespace Plant01.WCS.Cores.Drivers
{
    public class Stacker(string udid, string ipAddr, ushort port)
        : SiemensS1200(ipAddr, port)
    {
        /// <summary>
        /// 设备数据
        /// </summary>
        public StackerData Data { get; } = new() { UDID = udid };

        #region 数据读取
        /// <summary>
        /// 数据读取
        /// </summary>
        /// <returns></returns>
        public async Task<Response> ReadAsync()
        {
            if (!Data.IsConnected)
            {
                return Response.ToFail($"[ {Data.UDID} ] 未连接");
            }

            var result = await ReadAsync("DB10.0", 122);
            if (result.IsSuccess)
            {
                var bytes = result.Data;


                Data.HeartBeat = Transform.ToUInt16(bytes, 0);
                Data.RunningMode = Transform.ToInt16(bytes, 2) == 1 ? RunningModeEnum.Automatic : RunningModeEnum.Manual;

                Data.IsScanned = Transform.ToInt16(bytes, 4) == 1;
                Data.ScannedCode = Transform.ToString(bytes, 6, 20);

                Data.L1Code = Transform.ToString(bytes, 26, 20);
                Data.L2Code = Transform.ToString(bytes, 46, 20);

                Data.IsL1Scanned = Transform.ToInt16(bytes, 66) == 1;
                Data.IsL2Scanned = Transform.ToInt16(bytes, 68) == 1;

                Data.IsL1Delivery = Transform.ToInt16(bytes, 74) == 1;
                Data.IsL2Delivery = Transform.ToInt16(bytes, 76) == 1;

                Data.L1ContainerCode = Transform.ToString(bytes, 78, 20);
                Data.L2ContainerCode = Transform.ToString(bytes, 98, 20);

                Data.IsL1ContainerScanned = Transform.ToInt16(bytes, 118) == 1;
                Data.IsL2ContainerScanned = Transform.ToInt16(bytes, 120) == 1;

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
        public async Task<Response> WriteHeartBeatAsync()
        {
            var result = await WriteUInt16Async("DB11.0", heartBeatCounter++);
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

        #region 写入分流结果
        /// <summary>
        /// 写入分流结果
        /// </summary>
        /// <param name="isSucc">是否成功</param>
        /// <param name="line">分流线路</param>
        /// <returns></returns>
        public async Task<Response> WriteSortingResultAsync(bool isSucc, short line = 0)
        {
            var result = await WriteInt16Async("DB11.2", [(isSucc ? (short)1 : (short)2), line]);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入分流复位
        /// <summary>
        /// 写入分流复位
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteSortingResetAsync()
        {
            var result = await WriteInt16Async("DB11.2", [0, 0]);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L1扫码确认
        /// <summary>
        /// 写入L1扫码确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL1ScanConfirmAsync()
        {
            var result = await WriteInt16Async("DB11.6", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L1扫码复位
        /// <summary>
        /// 写入L1扫码复位
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL1ScanResetAsync()
        {
            var result = await WriteInt16Async("DB11.6", 0);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L2扫码确认
        /// <summary>
        /// 写入L2扫码确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL2ScanConfirmAsync()
        {
            var result = await WriteInt16Async("DB11.8", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L2扫码复位
        /// <summary>
        /// 写入L2扫码复位
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL2ScanResetAsync()
        {
            var result = await WriteInt16Async("DB11.8", 0);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L1出站确认
        /// <summary>
        /// 写入L1出站确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL1DeliveryConfirmAsync()
        {
            var result = await WriteInt16Async("DB11.14", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L1出站复位
        /// <summary>
        /// 写入L1出站复位
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL1DeliveryResetAsync()
        {
            var result = await WriteInt16Async("DB11.14", 0);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L2出站确认
        /// <summary>
        /// 写入L2出站确认
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL2DeliveryConfirmAsync()
        {
            var result = await WriteInt16Async("DB11.16", 1);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion

        #region 写入L2出站复位
        /// <summary>
        /// 写入L2出站复位
        /// </summary>
        /// <returns></returns>
        public async Task<Response> WriteL2DeliveryResetAsync()
        {
            var result = await WriteInt16Async("DB11.16", 0);
            if (result.IsSuccess)
            {
                return Response.ToSuccess();
            }
            return Response.ToFail(result.Message);
        }
        #endregion
    }
}

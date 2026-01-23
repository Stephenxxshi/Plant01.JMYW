using System.Text;

using HslCommunication.Core;

namespace Plant01.Drivers
{
    /// <summary>
    /// 数据转换
    /// </summary>
    public class TransformBase(IByteTransform byteTransform)
    {
        private IByteTransform Transform { get; } = byteTransform;

        #region 转换成 byte
        /// <summary>
        /// 转换成 byte
        /// </summary>
        /// <param name="value"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public byte ToByte(byte[] value, int index)
        {
            return Transform.TransByte(value, index);
        }
        #endregion

        #region 转换成 byte[]
        /// <summary>
        /// 转换成 byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public byte[] ToByteArray(short value)
        {
            return Transform.TransByte(value);
        }

        /// <summary>
        /// 转换成 byte[]
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public byte[] ToByteArray(int value)
        {
            return Transform.TransByte(value);
        }

        /// <summary>
        /// 转换成 byte[]
        /// </summary>
        /// <param name="value">等待转化的数据</param>
        /// <param name="length">转换之后的数据长度</param>
        /// <returns></returns>
        public byte[] ToByteArray(string value, int length)
        {
            return Transform.TransByte(value, length, Encoding.ASCII);
        }
        #endregion

        #region 转换成 stirng
        /// <summary>
        /// 转换成 string
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="index"></param>
        /// <param name="length">读取的数组长度</param>
        /// <returns></returns>
        public string ToString(byte[] buffer, int index, int length)
        {
            if (buffer == null)
            {
                return string.Empty;
            }
            return Transform.TransString(buffer, index, length, Encoding.ASCII)
                .Replace("\r", "")
                .Replace("\n", "")
                .Replace("\u0000", "")
                .TrimEnd('\0')
                .Trim();
        }
        #endregion

        #region 转换成 short
        /// <summary>
        /// 转换成 short
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public short ToInt16(byte[] buffer, int index)
        {
            return Transform.TransInt16(buffer, index);
        }
        #endregion

        #region 转换成 ushort
        /// <summary>
        /// 转换成 ushort
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public ushort ToUInt16(byte[] buffer, int index)
        {
            return Transform.TransUInt16(buffer, index);
        }
        #endregion

        #region 转换成 int
        /// <summary>
        /// 转换成 ushort
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public int ToInt32(byte[] buffer, int index)
        {
            return Transform.TransInt32(buffer, index);
        }
        #endregion

        #region 转换成 uint
        /// <summary>
        /// 转换成 uint
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public uint ToUInt32(byte[] buffer, int index)
        {
            return Transform.TransUInt32(buffer, index);
        }
        #endregion

        #region 转换成 float
        /// <summary>
        /// 转换成 float
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public float ToSingle(byte[] buffer, int index)
        {
            return Transform.TransSingle(buffer, index);
        }
        #endregion

        #region 转换成 bool
        /// <summary>
        /// 转换成 bool
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <returns></returns>
        public bool ToBool(byte[] buffer, int index)
        {
            return Transform.TransBool(buffer, index);
        }
        #endregion

        #region 转换成 bool[]
        /// <summary>
        /// 转换成 bool[]
        /// </summary>
        /// <param name="buffer">缓存数据</param>
        /// <param name="index">索引位置</param>
        /// <param name="length">长度</param>
        /// <returns></returns>
        public bool[] ToBoolArray(byte[] buffer, int index, int length)
        {
            return Transform.TransBool(buffer, index, length);
        }
        #endregion
    }
}

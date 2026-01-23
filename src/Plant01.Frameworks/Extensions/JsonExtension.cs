using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Plant01.Frameworks.Extensions
{
    public static class JsonExtension
    {
        #region JsonSettings
        /// <summary>
        /// JsonSettings
        /// </summary>
        public static JsonSerializerSettings JsonSettings { get; } = new()
        {
            //NullValueHandling = NullValueHandling.Ignore,
            //DefaultValueHandling = DefaultValueHandling.Include,
            ReferenceLoopHandling = ReferenceLoopHandling.Error,
            // ContractResolver = new CamelCasePropertyNamesContractResolver { IgnoreSerializableAttribute = true },
            ContractResolver = new DefaultContractResolver(),
            Formatting = Formatting.None,
            DateFormatString = "yyyy-MM-dd HH:mm:ss",
            DateFormatHandling = DateFormatHandling.IsoDateFormat,
            DateParseHandling = DateParseHandling.DateTimeOffset,
            DateTimeZoneHandling = DateTimeZoneHandling.Local,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            FloatFormatHandling = FloatFormatHandling.String,
            FloatParseHandling = FloatParseHandling.Double,
            Error = (sender, error) => error.ErrorContext.Handled = true
        };
        #endregion

        #region JsonLoadSettings
        /// <summary>
        /// JsonLoadSettings
        /// </summary>
        public static JsonLoadSettings JsonLoadSettings { get; } = new()
        {
            LineInfoHandling = LineInfoHandling.Ignore
        };
        #endregion

        #region 序列化
        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="value">需要序列化的对象</param>
        /// <returns>序列化后的JSON字符串</returns>
        public static string Serialize(this object value)
        {
            return JsonConvert.SerializeObject(value, JsonSettings);
        }
        #endregion

        #region 反序列化
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <typeparam name="T">需要反序列化的为的指定T类</typeparam>
        /// <param name="value">JSON字符串</param>
        /// <returns>返回反序列话后的数据类型T</returns>
        public static T Deserialize<T>(this string value)
        {
            return JsonConvert.DeserializeObject<T>(value, JsonSettings);
        }
        #endregion

        #region 解析 JSON
        /// <summary>
        /// 解析 JSON
        /// </summary>
        /// <param name="value]"></param>
        /// <returns></returns>
        public static bool TryParseJson(this string value, out JToken token)
        {
            try
            {
                token = JToken.Parse(value, JsonLoadSettings);
                return true;
            }
            catch
            {
                token = default;
                return false;
            }
        }
        #endregion

        #region GetNode
        /// <summary>
        /// GetNode
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static JToken? GetNode(this JToken token, string key)
        {
            if (!token.HasValues || token[key] == null)
            {
                return default;
            }
            return token.Value<JToken>(key);
        }
        #endregion

        #region GetArray
        /// <summary>
        /// GetArray
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static JArray? GetArray(this JToken token, string key)
        {
            if (!token.HasValues || token[key] == null)
            {
                return default;
            }
            return token.Value<JArray>(key);
        }
        #endregion

        #region AsArray
        /// <summary>
        /// AsArray
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static JArray AsArray(this JToken token)
        {
            if (token.Type == JTokenType.Array)
                return token as JArray;

            return default;
        }
        #endregion

        #region 获取 String
        /// <summary>
        /// 获取 String
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetString(this JToken token, string key)
        {
            if (token == null || !token.HasValues || token[key] == null)
            {
                return default;
            }
            return token.Value<string>(key);
        }
        #endregion

        #region 获取 Int16
        /// <summary>
        /// 获取 Int16
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static short GetInt16(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (short.TryParse(value, out short result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 UInt16
        /// <summary>
        /// 获取 UInt16
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static ushort GetUInt16(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (ushort.TryParse(value, out ushort result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 Int32
        /// <summary>
        /// 获取 Int32
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static int GetInt32(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 UInt32
        /// <summary>
        /// 获取 UInt32
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static uint GetUInt32(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (uint.TryParse(value, out uint result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 Int64
        /// <summary>
        /// 获取 Int64
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static long GetInt64(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (long.TryParse(value, out long result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 UInt64
        /// <summary>
        /// 获取 UInt64
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static ulong GetUInt64(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (ulong.TryParse(value, out ulong result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 Float
        /// <summary>
        /// 获取 Float
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static float GetFloat(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (float.TryParse(value, out float result))
            {
                return result;
            }
            return default;
        }
        #endregion

        #region 获取 DateTime
        /// <summary>
        /// 获取 DateTime
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static DateTime GetDateTime(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (DateTime.TryParse(value, out DateTime result))
            {
                return result;
            }
            return DateTime.MinValue;
        }
        #endregion

        #region 获取 Boolean
        /// <summary>
        /// 获取 DateTime
        /// </summary>
        /// <param name="token"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool GetBoolean(this JToken token, string key)
        {
            var value = token.GetString(key);
            if (bool.TryParse(value, out bool result))
            {
                return result;
            }
            return default;
        }
        #endregion
    }
}
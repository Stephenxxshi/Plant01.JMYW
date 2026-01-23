using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Plant01.WCS.Cores.Helpers
{
    /// <summary>
    /// 斑马打印机
    /// </summary>
    public static class ZebraHelper
    {
        #region Fnthex32 (8参)
        /// <summary>
        /// 中文处理
        /// </summary>
        /// <param name="barcodeText">待转变中文内容</param>
        /// <param name="fontName">字体名称</param>
        /// <param name="orient">旋转角度0,90,180,270</param>
        /// <param name="height">字体高度</param>
        /// <param name="width">字体宽度，通常是0</param>
        /// <param name="isBold">1 变粗,0 正常</param>
        /// <param name="isItalic">1 斜体,0 正常</param>
        /// <param name="returnBarcodeCMD">返回的图片字符</param>
        /// <returns>结果</returns>
        [DllImport("fnthex32.dll", CharSet = CharSet.Ansi)]
        private static extern int GETFONTHEX(string barcodeText,
            string fontName,
            int orient,
            int height,
            int width,
            int isBold,
            int isItalic,
            StringBuilder returnBarcodeCMD
        );
        #endregion

        #region 判断是否有中文
        /// <summary>
        /// 判断是否有中文
        /// </summary>
        /// <param name="fieldStr"></param>
        /// <returns></returns>
        private static bool ChkChinese(string fieldStr)
        {
            int nLen, nTmp;
            string sCharTmp;
            nLen = fieldStr.Length;
            for (nTmp = 0; nTmp < nLen; nTmp++)
            {
                sCharTmp = fieldStr.Substring(nTmp, 1);
                if (Convert.ToChar(sCharTmp) > 127 || Convert.ToChar(sCharTmp) < 0)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region 将中文转换成HEX字体送往PRINTER
        /// <summary>
        /// 将中文转换成HEX字体送往PRINTER
        /// </summary>
        /// <param name="content">中文内容</param>
        /// <param name="outstr">转换后的名称</param>
        /// <param name="fontName">字体名称</param>
        /// <param name="orient">旋转角度0,90,180,270</param>
        /// <param name="height">字体高度</param>
        /// <param name="width">字体宽度，通常是0</param>
        /// <param name="isBold">1 变粗,0 正常</param>
        /// <param name="isItalic">1 斜体,0 正常</param>
        /// <returns></returns>
        private static string ConvertChineseToHex(string content, string outstr, string fontName, int orient = 0, int height = 24, int width = 0, int isBold = 0, int isItalic = 0)
        {
            StringBuilder buf = new(content.Length * 1024);
            var nCount = GETFONTHEX(content, fontName, orient, height, width, isBold, isItalic, buf);
            buf = buf.Replace("OUTSTR01", outstr);

            return buf.ToString()[..(nCount + outstr.Length - 8 - 1)]; // 8-OUTSTR01的长度，1-末尾有个换行
        }
        #endregion

        #region 解析模板并绑定数值
        /// <summary>
        /// 解析模板并绑定数值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="label"></param>
        /// <param name="content"></param>
        /// <param name="fontSize"></param>
        /// <param name="orient"></param>
        /// <returns></returns>
        private static string ParseAndBindValue<T>(T label, string content, int fontSize, int orient = 0) where T : new()
        {
            try
            {
                var entityType = label.GetType();
                StringBuilder zpl = new();
                foreach (var item in entityType.GetRuntimeProperties())
                {
                    var fieldName = "{{" + item.Name + "}}";
                    var fieldValue = Convert.ToString(item.GetValue(label)) ?? string.Empty;
                    var start = content.IndexOf(fieldName);
                    if (start > -1)
                    {
                        if (ChkChinese(fieldValue))
                        {
                            // 解析字体段
                            var fontSegment = content.Split('^').Where(x => x.StartsWith('A')).FirstOrDefault();
                            if (!string.IsNullOrWhiteSpace(fontSegment))
                            {
                                var fontSegmentArray = fontSegment.Split(',');
                                if (!int.TryParse(fontSegmentArray[1], out int _fontSize))
                                {
                                    _fontSize = fontSize;
                                }
                                var hex = ConvertChineseToHex(fieldValue, item.Name, "仿宋", orient, _fontSize);

                                zpl.AppendLine(hex);
                                zpl.AppendLine(content.Replace(fieldName, $"^XG{item.Name}"));
                            }
                            else
                            {
                                zpl.AppendLine(content.Replace(fieldName, fieldValue));
                            }
                        }
                        else
                        {
                            zpl.AppendLine(content.Replace(fieldName, fieldValue));
                        }
                    }
                }
                if (zpl.Length == 0)
                {
                    zpl.AppendLine(content);
                }
                return zpl.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        #endregion

        #region 标签打印
        /// <summary>
        /// 标签打印
        /// </summary>
        public static async Task Print<TData>(string ipAddr, int port, string[] labels, TData contents) where TData : new()
        {
            StringBuilder builder = new();
            foreach (var label in labels)
            {
                builder.Append(ParseAndBindValue(contents, label, 18));
            }

            using var client = new TcpClient(AddressFamily.InterNetwork);
            try
            {
                await client.ConnectAsync(ipAddr, port).WaitAsync(TimeSpan.FromSeconds(30)).ConfigureAwait(false);

                var stream = client.GetStream();
                if (!stream.CanWrite)
                {
                    return;
                }

                await stream.WriteAsync(Encoding.UTF8.GetBytes(builder.ToString()));
                await stream.FlushAsync();
            }
            catch
            {
                throw;
            }
            finally
            {
                client.Close();
            }
        }
        #endregion
    }
}
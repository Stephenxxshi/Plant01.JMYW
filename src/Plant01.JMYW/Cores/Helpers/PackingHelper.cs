namespace Plant01.WCS.Cores.Helpers
{
    internal static class PackingHelper
    {
        #region MES槽位转换成PLC槽位 老版本
        /// <summary>
        /// MES槽位转换成PLC槽位
        /// </summary>
        /// <param name="productType">产品类型</param>
        /// <param name="lowerLeft">首抓位置</param>
        /// <param name="originalSolt">原始位置</param>
        /// <returns></returns>
        internal static int ConvertInitialSlot(string productType, bool lowerLeft, int originalSolt)
        {
            if (productType == "M32")
            {
                // 左下首抓
                if (lowerLeft)
                {
                    return originalSolt switch
                    {
                        1 => 17,
                        2 => 18,
                        3 => 19,
                        4 => 20,
                        5 => 21,
                        6 => 22,
                        7 => 23,
                        8 => 24,
                        17 => 1,
                        18 => 2,
                        19 => 3,
                        20 => 4,
                        21 => 5,
                        22 => 6,
                        23 => 7,
                        24 => 8,
                        _ => originalSolt
                    };
                }
                else
                {
                    return originalSolt switch
                    {
                        1 => 21,
                        2 => 22,
                        3 => 23,
                        4 => 24,
                        5 => 17,
                        6 => 18,
                        7 => 19,
                        8 => 20,
                        9 => 13,
                        10 => 14,
                        11 => 15,
                        12 => 16,
                        13 => 9,
                        14 => 10,
                        15 => 11,
                        16 => 12,
                        17 => 5,
                        18 => 6,
                        19 => 7,
                        20 => 8,
                        21 => 1,
                        22 => 2,
                        23 => 3,
                        24 => 4,
                        _ => originalSolt
                    };
                }
            }
            else
            {
                // 左下首抓
                if (lowerLeft)
                {
                    return originalSolt switch
                    {
                        1 => 17,
                        2 => 18,
                        3 => 19,
                        4 => 20,
                        5 => 21,
                        6 => 22,
                        7 => 23,
                        8 => 24,
                        9 => 25,
                        10 => 26,
                        11 => 27,
                        12 => 28,
                        13 => 29,
                        14 => 30,
                        15 => 31,
                        16 => 32,
                        17 => 1,
                        18 => 2,
                        19 => 3,
                        20 => 4,
                        21 => 5,
                        22 => 6,
                        23 => 7,
                        24 => 8,
                        25 => 9,
                        26 => 10,
                        27 => 11,
                        28 => 12,
                        29 => 13,
                        30 => 14,
                        31 => 15,
                        32 => 16,
                        _ => originalSolt
                    };
                }
                else
                {
                    return originalSolt switch
                    {
                        1 => 32,
                        2 => 31,
                        3 => 30,
                        4 => 29,
                        5 => 28,
                        6 => 27,
                        7 => 26,
                        8 => 25,
                        9 => 24,
                        10 => 23,
                        11 => 22,
                        12 => 21,
                        13 => 20,
                        14 => 19,
                        15 => 18,
                        16 => 17,
                        17 => 16,
                        18 => 15,
                        19 => 14,
                        20 => 13,
                        21 => 12,
                        22 => 11,
                        23 => 10,
                        24 => 9,
                        25 => 8,
                        26 => 7,
                        27 => 6,
                        28 => 5,
                        29 => 4,
                        30 => 3,
                        31 => 2,
                        32 => 1,
                        _ => originalSolt
                    };
                }
            }
        }
        #endregion

        #region MES槽位转换成PLC槽位
        /// <summary>
        /// 将第一套系统（行优先）的坐标 (row1, col1) 转换为第二套系统（列优先，从下往上）的坐标。
        /// </summary>
        /// <param name="row">托盘行数</param>
        /// <param name="column">托盘列数</param>
        /// <param name="row1">第一套系统的行号（1-based）</param>
        /// <param name="col1">第一套系统的列号（1-based）</param>
        /// <param name="startCorner">起始角落："left" 表示左下角开始（第M行第1列为1），
        ///                          "right" 表示右下角开始（第M行第N列为1）</param>
        /// <returns>第二套系统中的 (行号, 列号)，均为1-based</returns>
        /// <exception cref="ArgumentException">当参数无效时抛出</exception>
        /// <summary>
        /// 将第一套系统（行优先）的槽位编号转换为第二套系统（列优先、从下往上）的槽位编号。
        /// </summary>
        /// <param name="row">行数</param>
        /// <param name="column">列数</param>
        /// <param name="slot1">第一套系统的槽位编号（1 到 M*N）</param>
        /// <param name="startCorner">"left" 表示左下角开始，"right" 表示右下角开始</param>
        /// <returns>第二套系统中的槽位编号</returns>
        public static int ConvertSlotNumber(int row, int column, int slot1, bool leftDown)
        {
            if (row <= 0 || column <= 0)
                throw new ArgumentException("M 和 N 必须大于 0。");
            if (slot1 < 1 || slot1 > row * column)
                throw new ArgumentException($"slot1 必须在 1 到 {row * column} 之间。");

            // Step 1: 由 slot1 反推行列 (1-based)
            int i = (slot1 - 1) / column + 1;   // 行
            int j = (slot1 - 1) % column + 1;   // 列

            // Step 2: 计算第二套系统的编号
            int rowsBelow = row - i;         // 当前行下面有多少整行（即前面已编号的行数）

            if (leftDown)
            {
                return rowsBelow * column + j;
            }
            else // "right"
            {
                return rowsBelow * column + (column - j + 1);
            }
        }
        #endregion

        #region 解析PLC抓取段
        /// <summary>
        /// 解析PLC抓取段
        /// </summary>
        /// <param name="grabbedSegment">抓取段</param>
        /// <param name="grabbedArray">抓取信号</param>
        /// <param name="linePos">线位</param>
        /// <param name="slots">槽位</param>
        internal static void ParseGrabbedSegment(short grabbedSegment, bool[] grabbedArray, out short linePos, out int[] slots)
        {
            switch (grabbedSegment)
            {
                case 201:
                    linePos = 20;
                    slots = [1, 2, 3, 4];
                    break;
                case 202:
                    linePos = 20;
                    slots = [5, 6, 7, 8];
                    break;
                case 203:
                    linePos = 20;
                    slots = [9, 10, 11, 12];
                    break;
                case 204:
                    linePos = 20;
                    slots = [13, 14, 15, 16];
                    break;
                case 205:
                    linePos = 20;
                    slots = [17, 18, 19, 20];
                    break;
                case 206:
                    linePos = 20;
                    slots = [21, 22, 23, 24];
                    break;
                case 207:
                    linePos = 20;
                    slots = [25, 26, 27, 28];
                    break;
                case 208:
                    linePos = 20;
                    slots = [29, 30, 31, 32];
                    break;
                case 241:
                    linePos = 24;
                    slots = [1, 2, 3, 4];
                    break;
                case 242:
                    linePos = 24;
                    slots = [5, 6, 7, 8];
                    break;
                case 243:
                    linePos = 24;
                    slots = [9, 10, 11, 12];
                    break;
                case 244:
                    linePos = 24;
                    slots = [13, 14, 15, 16];
                    break;
                case 245:
                    linePos = 24;
                    slots = [17, 18, 19, 20];
                    break;
                case 246:
                    linePos = 24;
                    slots = [21, 22, 23, 24];
                    break;
                case 247:
                    linePos = 24;
                    slots = [25, 26, 27, 28];
                    break;
                case 248:
                    linePos = 24;
                    slots = [29, 30, 31, 32];
                    break;
                case 301:
                    linePos = 3;
                    slots = [1, 2, 3, 4];
                    break;
                case 302:
                    linePos = 3;
                    slots = [2, 3, 4, 5];
                    break;
                case 303:
                    linePos = 3;
                    slots = [3, 4, 5, 6];
                    break;
                case 304:
                    linePos = 3;
                    slots = [4, 5, 6, 7];
                    break;
                case 305:
                    linePos = 3;
                    slots = [5, 6, 7, 8];
                    break;
                default:
                    linePos = 0;
                    slots = [];
                    break;
            }
            ;
            //Instances.Logs.Add($"解析抓取段：{grabbedSegment}，线位：{linePos}，槽位：{string.Join(",", slots)}");

            #region 过滤没有抓取的槽位
            var _indexes = new List<int>();
            for (var i = 0; i < slots.Length; i++)
            {
                if (grabbedArray[i])
                {
                    _indexes.Add(slots[i]);
                }
            }
            slots = [.. _indexes];
            //Instances.Logs.Add($"过滤后槽位：{string.Join(",", slots)}");
            #endregion
        }
        #endregion

        #region 解析PLC放置段
        /// <summary>
        /// 解析PLC放置段
        /// </summary>
        /// <param name="productType">产品类型</param>
        /// <param name="putSegment">放置段</param>
        /// <param name="grabbedArray">抓取信号</param>
        /// <param name="floor">层</param>
        /// <param name="slots">槽位</param>
        internal static void ParsePutSegment(string productType, short putSegment, bool[] grabbedArray, out short floor, out short[] slots)
        {
            floor = 0;
            if (putSegment <= 12)
            {
                floor = 1;
            }
            else if (putSegment > 12 && putSegment <= 24)
            {
                floor = 2;
            }
            else if (putSegment > 24 && putSegment <= 36)
            {
                floor = 3;
            }
            else if (putSegment > 36 && putSegment <= 48)
            {
                floor = 4;
            }
            else if (putSegment > 48 && putSegment <= 60)
            {
                floor = 5;
            }
            else if (putSegment > 60 && putSegment <= 72)
            {
                floor = 6;
            }
            else if (putSegment > 72 && putSegment <= 84)
            {
                floor = 7;
            }

            if (productType == "M32")
            {
                slots = (putSegment % 12) switch
                {
                    1 => [1, 2, 3, 4],
                    2 => [5, 6, 7, 8],
                    3 => [9, 10, 11, 12],
                    4 => [13, 14, 15, 16],
                    5 => [17, 18, 19, 20],
                    6 => [21, 22, 23, 24],
                    7 => [25, 26, 27, 28],
                    8 => [29, 30, 31, 32],
                    9 => [33, 34, 35, 36],
                    10 => [37, 38, 39, 40],
                    11 => [41, 42, 43, 44],
                    0 => [45, 46, 47, 48],
                    _ => []
                };
            }
            else if (productType == "M11")
            {
                slots = (putSegment % 12) switch
                {
                    1 => [1, 2, 3, 4],
                    2 => [5, 6, 7, 8],
                    3 => [9, 10, 11, 12],
                    4 => [13, 14, 15],
                    5 => [16, 17, 18, 19],
                    6 => [20, 21, 22, 23],
                    7 => [24, 25, 26, 27],
                    8 => [28, 29, 30],
                    9 => [31, 32, 33, 34],
                    10 => [35, 36, 37, 38],
                    11 => [39, 40, 41, 42],
                    0 => [43, 44, 45],
                    _ => []
                };
            }
            else
            {
                slots = [];
            }


            Instances.Logs.Add($"解析放置段：{putSegment}，层：{floor}，槽位：{string.Join(",", slots)}");

            #region 过滤没有抓取的槽位
            var _indexes = new List<short>();
            for (var i = 0; i < slots.Length; i++)
            {
                if (grabbedArray[i])
                {
                    _indexes.Add(slots[i]);
                }
            }
            slots = [.. _indexes];
            Instances.Logs.Add($"过滤后槽位：{string.Join(",", slots)}");
            #endregion
        }
        #endregion

        #region 解析PLC放置段
        /// <summary>
        /// 根据全局段编号（1-based）和掩码，获取对应的层号和有效元素列表。
        /// </summary>
        /// <param name="palletLay">层数（≥1）</param>
        /// <param name="palletRow">每层行数（≥1）</param>
        /// <param name="palletColumn">每行列数（≥1）</param>
        /// <param name="segmentId">全局段编号（从1开始）</param>
        /// <param name="mask">长度为4的布尔掩码，mask[0]对应段内第1个元素</param>
        /// <returns>(layer, elements)</returns>
        public static (int layer, int[] slots) GetSegmentElements(
            int palletLay, int palletRow, int palletColumn,
            int segmentId,
            bool[] mask)
        {
            Instances.Logs.Add($"解析放置段：层数={palletLay}，行数={palletRow}，列数={palletColumn}，段编号={segmentId}，掩码=[{string.Join(",", mask)}]");
            // 参数校验
            if (palletLay < 1 || palletRow < 1 || palletColumn < 1)
                throw new ArgumentException("L、M、N 必须 ≥ 1");
            if (mask == null || mask.Length != 4)
                throw new ArgumentException("mask 必须是非空且长度为 4 的布尔数组");
            if (segmentId < 1)
                throw new ArgumentOutOfRangeException(nameof(segmentId), "段编号必须 ≥ 1");

            const int SEG_SIZE = 4;
            int segmentsPerRow = (palletColumn + SEG_SIZE - 1) / SEG_SIZE;     // 每行段数（向上取整）
            int segmentsPerLayer = palletRow * segmentsPerRow;              // 每层段数
            int totalSegments = palletLay * segmentsPerLayer;               // 总段数

            if (segmentId > totalSegments)
                throw new ArgumentOutOfRangeException(nameof(segmentId),
                    $"段编号最大为 {totalSegments}，当前输入为 {segmentId}");

            // 转为 0-based 内部计算
            int seg0 = segmentId - 1;

            // 定位层（0-based）
            int layer0 = seg0 / segmentsPerLayer;
            int segInLayer0 = seg0 % segmentsPerLayer;

            // 定位行（0-based）
            int row0 = segInLayer0 / segmentsPerRow;
            int segInRow0 = segInLayer0 % segmentsPerRow;

            // 计算该段在行内的列范围（0-based）
            int startCol0 = segInRow0 * SEG_SIZE;
            int endCol0 = Math.Min(startCol0 + SEG_SIZE, palletColumn);
            int actualCount = endCol0 - startCol0; // 实际元素个数（1～4）

            // 计算该段第一个元素的自然数值（1-based）
            int totalCellsPerLayer = palletRow * palletColumn;
            int offsetFromLayerStart = row0 * palletColumn + startCol0; // 从本层起始到该段首元素的偏移（0-based）
            int firstValue = layer0 * totalCellsPerLayer + offsetFromLayerStart + 1;

            // 生成该段所有元素
            var rawElements = Enumerable.Range(firstValue, actualCount).ToList();

            // 应用掩码：只取前 actualCount 位中 mask[i] == true 的元素
            var filteredElements = new List<int>();
            for (int i = 0; i < actualCount; i++)
            {
                if (mask[i])
                    filteredElements.Add(rawElements[i]);
            }

            // 返回 1-based 层号
            return (layer: layer0 + 1, slots: filteredElements.ToArray());
        }
        #endregion
    }
}

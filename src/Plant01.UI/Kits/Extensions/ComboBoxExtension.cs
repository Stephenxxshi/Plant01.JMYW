using System.Windows.Controls;

using Plant01.Frameworks.Extensions;

namespace Plant01.UI.Kits.Extensions
{
    public class ComboBoxSets
    {
        /// <summary>
        /// 选项显示
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// 选项值
        /// </summary>
        public object Value { get; set; }
    }

    public static class ComboBoxExtension
    {
        #region 初始化下拉选项
        /// <summary>
        /// 初始化下拉选项
        /// </summary>
        /// <typeparam name="TEnum">选项显示的数据</typeparam>
        /// <param name="cb"></param>
        /// <param name="isAll">是否添加默认选择</param>
        /// <param name="selectedIndex">默认选中索引</param>
        public static void InitialValue<TEnum>(this ComboBox cb, bool isAll = true, int selectedIndex = 0)
            where TEnum : Enum
        {
            var data = new List<ComboBoxSets>();
            if (isAll)
            {
                data.Add(new ComboBoxSets { Text = "全部", Value = string.Empty });
            }
            foreach (Enum val in Enum.GetValues(typeof(TEnum)))
            {
                data.Add(new ComboBoxSets
                {
                    Text = val.GetDescription(),
                    Value = val.ToString()
                });
            }
            cb.ItemsSource = data;
            cb.SelectedIndex = selectedIndex;
        }
        #endregion

        #region 初始化下拉选项
        /// <summary>
        /// 初始化下拉选项
        /// </summary>
        /// <typeparam name="TEnum">选项显示的数据</typeparam>
        /// <param name="cb"></param>
        /// <param name="isAll">是否添加默认选择</param>
        /// <param name="selectedIndex">默认选中索引</param>
        public static void InitialValue(this ComboBox cb, ComboBoxSets[] items, bool isAll = true, int selectedIndex = 0)
        {
            if (isAll)
            {
                var all = new ComboBoxSets[]
                {
                    new() { Text = "全部", Value = string.Empty }
                };

                items = [.. all.Concat(items)];
            }

            cb.ItemsSource = items;
            cb.SelectedIndex = selectedIndex;
        }
        #endregion
    }
}
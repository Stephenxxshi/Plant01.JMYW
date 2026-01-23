using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;

namespace Plant01.UI.Controls
{
    public partial class CharacterBoxControl : UserControl
    {
        public CharacterBoxControl()
        {
            InitializeComponent();
        }

        #region 仅允许输入字符串
        /// <summary>
        /// 仅允许输入字符串
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CharacterBox_LimitCharacter(object sender, TextCompositionEventArgs e)
        {
            var regex = new Regex("[^a-zA-Z0-9-]+");
            e.Handled = regex.IsMatch(e.Text);
        }
        #endregion
    }
}
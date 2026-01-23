using System.Windows;

using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

using Plant01.UI.Kits.Dialog;
using Plant01.UI.Kits.Extensions;
using Plant01.WCS.Cores;
using Plant01.WCS.Cores.Forms.Entities;

namespace Plant01.WCS.Views.ShippingMarkTemplate
{
    public partial class UpdateWindow : Window
    {
        private ShippingMarkTemplateEntity Entity { get; }

        #region 默认
        private UpdateWindow()
        {
            InitializeComponent();
            InitializeEvent();
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="entity"></param>
        public UpdateWindow(ShippingMarkTemplateEntity entity) : this()
        {
            Entity = entity;
            // 初始数据
            InitializeData();
        }

        #region 初始事件
        /// <summary>
        /// 初始事件
        /// </summary>
        private void InitializeEvent()
        {
            Loaded += (sender, e) =>
            {
                MaxWidth = SystemParameters.WorkArea.Width;
                MaxHeight = SystemParameters.WorkArea.Height;
            };

            Closed += (sender, e) =>
            {
                Owner.HideWindowMask();
            };
        }
        #endregion

        #region 初始数据
        /// <summary>
        /// 初始数据
        /// </summary>
        private void InitializeData()
        {
            DataContext = Entity;
        }
        #endregion

        #endregion

        #region 用户关闭
        /// <summary>
        /// 用户关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
        #endregion

        #region 更新
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateHandler(object sender, RoutedEventArgs e)
        {
            if (DialogBox.Confirm("确认修改吗?") != MessageBoxResult.Yes)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(tbOrderNumber.Text))
            {
                DialogBox.Error("订单号必填");
                return;
            }

            Dispatcher.Invoke(async () =>
            {

                try
                {
                    var dbContext = await Instances.GetDbContextAsync();
                    await dbContext.ShippingMarkTemplate.Where(m => m.Id == Entity.Id)
                         .ExecuteUpdateAsync(e => e.SetProperty(p => p.OrderNumber, tbOrderNumber.Text)
                                                   .SetProperty(p => p.MaterialCode, tbMaterialCode.Text)
                                                   .SetProperty(p => p.Customer, tbCustomer.Text)
                                                   .SetProperty(p => p.Supplier, tbSupplier.Text)
                                                   .SetProperty(p => p.ProductModel, tbProductModel.Text)
                                                   .SetProperty(p => p.ProductName_1, tbProductName_1.Text)
                                                   .SetProperty(p => p.ProductName_2, tbProductName_2.Text)
                                                   .SetProperty(p => p.ProductName_3, tbProductName_3.Text)
                                                   .SetProperty(p => p.BatchQuantity, tbBatchQuantity.Value)
                                                   .SetProperty(p => p.Level, tbLevel.Text)
                                                   .SetProperty(p => p.Voltage, tbVoltage.Text)
                                                   .SetProperty(p => p.Resistance, tbResistance.Text)
                                                   .SetProperty(p => p.Capacity, tbCapacity.Text)
                                                   .SetProperty(p => p.RoHS, tbRoHS.Text)
                                                   .SetProperty(p => p.Remark, tbRemark.Text)
                                                   .SetProperty(p => p.TemplatePath, tbTemplatePath.Text)
                                                   .SetProperty(p => p.UpdatedAt, DateTime.Now));

                    DialogBox.Success("修改成功");
                    DialogResult = true;
                }
                catch (Exception ex)
                {
                    DialogBox.Error(ex.Message);
                }
            });
        }
        #endregion

        #region 文件选择
        /// <summary>
        /// 文件选择
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FileChooseHandler(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Filter = "标签文件|*.prn",
                AddExtension = true,
                InitialDirectory = AppDomain.CurrentDomain.BaseDirectory
            };
            if (dialog.ShowDialog() == true)
            {
                tbTemplatePath.Text = dialog.FileName;
            }
        }
        #endregion
    }
}

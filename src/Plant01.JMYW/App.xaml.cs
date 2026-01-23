using System.Configuration;
using System.Text;
using System.Windows;

using Plant01.Frameworks.Utilities;
using Plant01.UI.Helpers;
using Plant01.UI.Kits.Dialog;
using Plant01.WCS.Cores.Repositories;
using Plant01.WCS.Views;

namespace Plant01.WCS
{
    public partial class App : Application
    {
        #region 初始化
        private readonly Mutex mutex;
        public App()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            mutex = new(true, "Plant01.JMYW");
        }
        #endregion

        #region OnStartup
        /// <summary>
        /// OnStartup
        /// </summary>
        /// <param name="e"></param>
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                DialogBox.Error("程序已在运行中");
                Environment.Exit(0);
                return;
            }

            // 初始异常处理
            InitializeHandler();

            // 初始MES
            InitializeMes();

#if !DEBUG
            Win32Utility.SetAutoStart();
#endif
            // 判断是否授权
            var isAuthorized = await LicensesHelper.IsAuthorized();
#if DEBUG
            isAuthorized = true;
#endif
            if (!isAuthorized)
            {
                var licenseWindow = new LicenseWindow();
                licenseWindow.Show();
            }
            else
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
            }
        }
        #endregion

        #region 初始异常处理
        /// <summary>
        /// 初始异常处理
        /// </summary>
        private void InitializeHandler()
        {
            DispatcherUnhandledException += (s, e) =>
            {
                LogUtility.LogError(e.Exception, "DispatcherUnhandledException");
                e.Handled = true;
            };

            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                LogUtility.LogError(e.Exception, "UnobservedTaskException");
                e.SetObserved();
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = (Exception)e.ExceptionObject;
                DialogBox.Error(ex.Message);
                LogUtility.LogError(ex, "UnhandledException");
            };
        }
        #endregion

        #region 初始MES配置
        /// <summary>
        /// 初始异常处理
        /// </summary>
        private static void InitializeMes()
        {

            MesRepository.Initialize(
                ConfigurationManager.AppSettings["Account"],
                ConfigurationManager.AppSettings["PackInUrl"],
                ConfigurationManager.AppSettings["PackOutUrl"]
            );
        }
        #endregion
    }
}
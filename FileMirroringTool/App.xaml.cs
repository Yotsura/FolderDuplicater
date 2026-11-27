using System.Threading;
using System.Windows;

namespace FileMirroringTool
{
    /// <summary>
    /// App.xaml の相互作用ロジック
    /// </summary>
    public partial class App : Application
    {
        private const string MutexName = @"Local\FileMirroringTool.8f47c6d2-51ab-4bd0-9c42-3c83c0a7361e";
        private static Mutex mutex;

        public App()
        {
            bool createdNew;
            mutex = new Mutex(true, MutexName, out createdNew);

            if (!createdNew)
            {
                MessageBox.Show("アプリケーションは既に実行中です。");
                Shutdown();
                return;
            }

            Exit += OnAppExit;
        }

        private void OnAppExit(object sender, ExitEventArgs e)
        {
            mutex?.ReleaseMutex();
            mutex = null;
        }
    }
}

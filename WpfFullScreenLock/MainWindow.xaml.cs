using System.Windows;
using System.Windows.Input;
using System.Diagnostics;

namespace WpfFullScreenLock
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Escape) return;
            
            // 退出全螢幕：恢復邊框與視窗大小
            WindowStyle = WindowStyle.SingleBorderWindow;
            ResizeMode = ResizeMode.CanResize;
            WindowState = WindowState.Normal;
            Topmost = false;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("You can't close me!");
        }
        
        private void ShutdownButton_Click(object sender, RoutedEventArgs e)
        {
            // 立即關機
            Process.Start("shutdown", "/s /t 0");
        }
    }
}
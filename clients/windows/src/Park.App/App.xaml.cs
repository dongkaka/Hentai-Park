using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Park.App.Interop;
using Park.App.Services;
using Park.App.Shell;
using Park.Core.Diagnostics;
using Park.Engine.Runtime;
using Windows.UI;

namespace Park.App;

public partial class App : Application
{
    private MainWindow? _window;

    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                AppLog.Instance.RecordCrashSync(ex);
        };
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        WebViewJsEngine.BindUiThread();
        var status = new TextBlock
        {
            Text = "HentaiPark",
            FontSize = 28,
            Foreground = new SolidColorBrush(Color.FromArgb(255, 236, 233, 227)),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var splash = ShowStartupShell(status);
        try
        {
            await Task.Run(() => AppHost.Instance.InitializeAsync());
            _window = new MainWindow();
            // 先关掉启动壳再激活主窗口，避免它的输入桥留在新窗口客户区上。
            splash.Close();
            _window.Activate();
        }
        catch (Exception ex)
        {
            AppLog.Instance.RecordCrashSync(ex);
            status.Text = "加载失败";
            status.FontSize = 18;
        }
    }

    private static Window ShowStartupShell(TextBlock status)
    {
        var window = new Window { Title = "HentaiPark" };
        var root = new Grid
        {
            Background = new SolidColorBrush(Color.FromArgb(255, 17, 16, 15)),
        };
        var stack = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 16,
        };
        stack.Children.Add(status);
        stack.Children.Add(new ProgressRing
        {
            IsActive = true,
            Width = 36,
            Height = 36,
            Foreground = new SolidColorBrush(Color.FromArgb(255, 217, 119, 87)),
        });
        root.Children.Add(stack);
        window.Content = root;
        NativeWindowHelper.ResizeWindow(window, 1440, 900);
        window.Activate();
        return window;
    }

    private static void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        AppLog.Instance.RecordCrashSync(e.Exception);
    }
}

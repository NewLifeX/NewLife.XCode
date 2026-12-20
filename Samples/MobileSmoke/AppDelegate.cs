#if IOS
using Foundation;
using UIKit;

namespace MobileSmoke;

/// <summary>iOS 应用入口</summary>
public class Application
{
    /// <summary>主入口</summary>
    /// <param name="args">命令行参数</param>
    public static void Main(String[] args) => UIApplication.Main(args, null, typeof(AppDelegate));
}

/// <summary>iOS 冒烟入口：连接场景时执行检查并写入 smoke.json</summary>
[Register("AppDelegate")]
public class AppDelegate : UIApplicationDelegate
{
    /// <summary>使用 Info.plist 中的默认窗口场景配置</summary>
    /// <param name="application">应用</param>
    /// <param name="connectingSceneSession">正在连接的场景会话</param>
    /// <param name="options">连接选项</param>
    /// <returns>场景配置</returns>
    public override UISceneConfiguration GetConfiguration(UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options) =>
        new("Default Configuration", connectingSceneSession.Role);
}

/// <summary>iOS 27 要求的窗口场景生命周期；无界面冒烟也保持有效的场景连接</summary>
[Register("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
    /// <summary>场景持有的窗口</summary>
    public UIWindow? Window { get; set; }

    /// <summary>连接场景后运行检查，再创建窗口</summary>
    /// <param name="scene">窗口场景</param>
    /// <param name="session">场景会话</param>
    /// <param name="connectionOptions">连接选项</param>
    public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        var (pass, fail, _) = Smoke.Run();
        Console.WriteLine(fail == 0 ? $"SMOKE_OK pass={pass}" : $"SMOKE_FAIL pass={pass} fail={fail}");

        if (scene is UIWindowScene windowScene)
        {
            Window = new UIWindow(windowScene);
            Window.RootViewController = new UIViewController();
            Window.MakeKeyAndVisible();
        }
    }
}
#endif

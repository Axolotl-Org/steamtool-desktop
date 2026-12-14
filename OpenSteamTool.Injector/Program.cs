namespace OpenSteamTool.Injector;

static class Program
{
    /// <summary>
    /// 应用程序主入口
    /// </summary>
    [STAThread]
    static void Main()
    {
        Application.Run(new MainForm());
    }
}

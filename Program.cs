namespace TimerApp;

static class Program
{
    /// <summary>
    /// 应用程序入口点
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

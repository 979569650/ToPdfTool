using DocToPdfConverter.Commands;
using QuestPDF.Infrastructure;

namespace DocToPdfConverter
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // 配置 QuestPDF 许可证 (Community License)
            QuestPDF.Settings.License = LicenseType.Community;

            if (args.Length > 0)
            {
                // 命令行模式
                var result = CommandLineHandler.Process(args).GetAwaiter().GetResult();
                Environment.ExitCode = result;
            }
            else
            {
                // GUI 模式
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
        }
    }
}

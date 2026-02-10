using CommandLine;
using DocToPdfConverter.Models;
using DocToPdfConverter.Services;

namespace DocToPdfConverter.Commands
{
    /// <summary>
    /// 命令行选项
    /// </summary>
    public class CommandLineOptions
    {
        [Option('i', "input", Required = true, HelpText = "输入文件路径或目录路径")]
        public string Input { get; set; } = string.Empty;

        [Option('o', "output", Required = false, HelpText = "输出 PDF 文件路径或目录路径（可选）")]
        public string? Output { get; set; }

        [Option('d', "delete-source", Required = false, Default = false, HelpText = "转换后删除源文件")]
        public bool DeleteSource { get; set; }

        [Option('m', "margin", Required = false, Default = 20, HelpText = "页边距（毫米）")]
        public float Margin { get; set; }

        [Option('f', "font", Required = false, Default = "Arial", HelpText = "字体名称")]
        public string Font { get; set; } = "Arial";

        [Option('s', "fontsize", Required = false, Default = 12, HelpText = "字体大小")]
        public float FontSize { get; set; }

        [Option('r', "recursive", Required = false, Default = false, HelpText = "递归处理子目录")]
        public bool Recursive { get; set; }

        [Option('v', "verbose", Required = false, Default = false, HelpText = "显示详细信息")]
        public bool Verbose { get; set; }
    }

    /// <summary>
    /// 命令行处理器
    /// </summary>
    public class CommandLineHandler
    {
        public static async Task<int> Process(string[] args)
        {
            return await Parser.Default.ParseArguments<CommandLineOptions>(args)
                .MapResult(async options => await Run(options), _ => Task.FromResult(1));
        }

        private static async Task<int> Run(CommandLineOptions options)
        {
            // 验证输入路径
            if (!File.Exists(options.Input) && !Directory.Exists(options.Input))
            {
                Console.WriteLine($"错误: 输入路径不存在: {options.Input}");
                return 1;
            }

            // 构建转换选项
            var conversionOptions = new ConversionOptions
            {
                OutputPath = options.Output,
                DeleteSourceFile = options.DeleteSource,
                MarginTop = options.Margin,
                MarginBottom = options.Margin,
                MarginLeft = options.Margin,
                MarginRight = options.Margin,
                FontName = options.Font,
                FontSize = options.FontSize
            };

            var service = new DocumentConversionService();

            if (File.Exists(options.Input))
            {
                // 单文件转换
                if (options.Verbose)
                    Console.WriteLine($"开始转换文件: {options.Input}");

                var result = await service.ConvertAsync(options.Input, conversionOptions);

                if (result.Success)
                {
                    Console.WriteLine($"转换成功: {result.OutputFilePath}");
                    return 0;
                }
                else
                {
                    Console.WriteLine($"转换失败: {result.ErrorMessage}");
                    return 1;
                }
            }
            else if (Directory.Exists(options.Input))
            {
                // 目录批量转换
                if (options.Verbose)
                    Console.WriteLine($"开始批量转换目录: {options.Input}");

                var results = await service.ConvertDirectoryAsync(options.Input, conversionOptions, options.Recursive);

                var successCount = results.Count(r => r.Success);
                var failCount = results.Count(r => !r.Success);

                Console.WriteLine($"转换完成: 成功 {successCount} 个, 失败 {failCount} 个");

                if (options.Verbose)
                {
                    foreach (var result in results.Where(r => !r.Success))
                    {
                        Console.WriteLine($"  失败: {result.ErrorMessage}");
                    }
                }

                return failCount > 0 ? 1 : 0;
            }

            return 1;
        }
    }
}

using DocToPdfConverter.Models;

namespace DocToPdfConverter.Services
{
    /// <summary>
    /// 文档转换服务
    /// </summary>
    public class DocumentConversionService
    {
        /// <summary>
        /// 将指定文件转换为 PDF
        /// </summary>
        /// <param name="inputPath">输入文件路径</param>
        /// <param name="options">转换选项</param>
        /// <returns>转换结果</returns>
        public async Task<ConversionResult> ConvertAsync(string inputPath, ConversionOptions options)
        {
            // 验证输入文件是否存在
            if (!File.Exists(inputPath))
            {
                return new ConversionResult
                {
                    Success = false,
                    ErrorMessage = $"输入文件不存在: {inputPath}"
                };
            }

            // 设置输入路径，供转换器使用
            options.InputPath = inputPath;

            // 获取对应的转换器
            var converter = Converters.ConverterFactory.GetConverter(inputPath);
            if (converter == null)
            {
                return new ConversionResult
                {
                    Success = false,
                    ErrorMessage = $"不支持的文件类型: {Path.GetExtension(inputPath)}"
                };
            }

            // 确定输出路径
            var outputPath = options.OutputPath;
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                var directory = Path.GetDirectoryName(inputPath);
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputPath);
                outputPath = Path.Combine(directory ?? string.Empty, $"{fileNameWithoutExtension}.pdf");
            }
            else
            {
                // 如果指定的输出路径是已存在的目录，则在该目录下生成文件
                // 或者路径以分隔符结尾，也视为目录
                if (Directory.Exists(outputPath) || outputPath.EndsWith(Path.DirectorySeparatorChar.ToString()) || outputPath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
                {
                    var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(inputPath);
                    outputPath = Path.Combine(outputPath, $"{fileNameWithoutExtension}.pdf");
                }
            }

            // 执行转换
            var result = await converter.ConvertToPdfAsync(inputPath, outputPath, options);

            // 转换成功后删除源文件（如果需要）
            if (result.Success && options.DeleteSourceFile)
            {
                try
                {
                    File.Delete(inputPath);
                }
                catch (Exception ex)
                {
                    result.ErrorMessage = $"转换成功，但删除源文件失败: {ex.Message}";
                }
            }

            return result;
        }

        /// <summary>
        /// 批量转换多个文件
        /// </summary>
        /// <param name="inputPaths">输入文件路径列表</param>
        /// <param name="options">转换选项</param>
        /// <returns>转换结果列表</returns>
        public async Task<List<ConversionResult>> ConvertBatchAsync(List<string> inputPaths, ConversionOptions options)
        {
            var results = new List<ConversionResult>();

            foreach (var inputPath in inputPaths)
            {
                var result = await ConvertAsync(inputPath, options);
                results.Add(result);
            }

            return results;
        }

        /// <summary>
        /// 批量转换目录下所有支持的文件
        /// </summary>
        /// <param name="directoryPath">目录路径</param>
        /// <param name="options">转换选项</param>
        /// <param name="recursive">是否递归处理子目录</param>
        /// <returns>转换结果列表</returns>
        public async Task<List<ConversionResult>> ConvertDirectoryAsync(string directoryPath, ConversionOptions options, bool recursive = false)
        {
            if (!Directory.Exists(directoryPath))
            {
                return new List<ConversionResult>
                {
                    new ConversionResult
                    {
                        Success = false,
                        ErrorMessage = $"目录不存在: {directoryPath}"
                    }
                };
            }

            var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var allFiles = Directory.GetFiles(directoryPath, "*.*", searchOption);

            var supportedFiles = new List<string>();
            foreach (var file in allFiles)
            {
                var docType = Converters.ConverterFactory.GetDocumentType(file);
                if (docType != Models.DocumentType.Unknown)
                {
                    supportedFiles.Add(file);
                }
            }

            return await ConvertBatchAsync(supportedFiles, options);
        }
    }
}

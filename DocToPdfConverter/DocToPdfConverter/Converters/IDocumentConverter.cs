using DocToPdfConverter.Models;

namespace DocToPdfConverter.Converters
{
    /// <summary>
    /// 文档转换器接口
    /// </summary>
    public interface IDocumentConverter
    {
        /// <summary>
        /// 支持的文档类型
        /// </summary>
        DocumentType SupportedType { get; }

        /// <summary>
        /// 将文档转换为 PDF
        /// </summary>
        /// <param name="inputPath">输入文件路径</param>
        /// <param name="outputPath">输出 PDF 文件路径</param>
        /// <param name="options">转换选项</param>
        /// <returns>转换结果</returns>
        Task<ConversionResult> ConvertToPdfAsync(string inputPath, string outputPath, ConversionOptions options);
    }

    /// <summary>
    /// 转换器工厂
    /// </summary>
    public static class ConverterFactory
    {
        /// <summary>
        /// 根据文件扩展名获取对应的转换器
        /// </summary>
        public static IDocumentConverter? GetConverter(string filePath)
        {
            var docType = GetDocumentType(filePath);
            return docType switch
            {
                DocumentType.Txt => new TxtToPdfConverter(),
                DocumentType.Md => new MdToPdfConverter(),
                DocumentType.Doc => new DocxToPdfConverter(),
                DocumentType.Docx => new DocxToPdfConverter(),
                DocumentType.Rtf => new DocxToPdfConverter(),
                DocumentType.Image => new ImageToPdfConverter(),
                _ => null
            };
        }

        /// <summary>
        /// 根据文件路径获取文档类型
        /// </summary>
        public static DocumentType GetDocumentType(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return DocumentType.Unknown;

            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension switch
            {
                ".txt" => DocumentType.Txt,
                ".md" or ".markdown" => DocumentType.Md,
                ".doc" => DocumentType.Doc,
                ".docx" => DocumentType.Docx,
                ".rtf" => DocumentType.Rtf,
                ".html" or ".htm" => DocumentType.Html,
                ".jpg" or ".jpeg" or ".png" or ".bmp" or ".gif" or ".webp" => DocumentType.Image,
                _ => DocumentType.Unknown
            };
        }
    }
}

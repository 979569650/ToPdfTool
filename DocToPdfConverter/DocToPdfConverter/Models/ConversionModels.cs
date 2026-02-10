namespace DocToPdfConverter.Models
{
    /// <summary>
    /// 支持的文档类型
    /// </summary>
    public enum DocumentType
    {
        Unknown,
        Txt,
        Md,      // Markdown
        Doc,     // Legacy Word (.doc)
        Docx,    // Word (.docx)
        Rtf,     // Rich Text Format
        Html,    // HTML
        Image    // Images (JPG, PNG, etc.)
    }

    /// <summary>
    /// 转换选项
    /// </summary>
    public class ConversionOptions
    {
        /// <summary>
        /// 是否在转换后删除源文件
        /// </summary>
        public bool DeleteSourceFile { get; set; } = false;

        /// <summary>
        /// 页边距 (毫米)
        /// </summary>
        public float MarginTop { get; set; } = 20;
        public float MarginBottom { get; set; } = 20;
        public float MarginLeft { get; set; } = 20;
        public float MarginRight { get; set; } = 20;

        /// <summary>
        /// 字体名称
        /// </summary>
        public string FontName { get; set; } = "Microsoft YaHei";

        /// <summary>
        /// 字体大小
        /// </summary>
        public float FontSize { get; set; } = 12;

        /// <summary>
        /// 输入文件路径（用于解析相对路径资源）
        /// </summary>
        public string? InputPath { get; set; }

        /// <summary>
        /// 输出 PDF 路径（如果不指定，则在原文件同目录下生成）
        /// </summary>
        public string? OutputPath { get; set; }
    }

    /// <summary>
    /// 转换结果
    /// </summary>
    public class ConversionResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 输出 PDF 文件路径
        /// </summary>
        public string? OutputFilePath { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}

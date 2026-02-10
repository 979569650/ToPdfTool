using DocToPdfConverter.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DocToPdfConverter.Converters
{
    /// <summary>
    /// TXT 文件转 PDF 转换器
    /// </summary>
    public class TxtToPdfConverter : IDocumentConverter
    {
        public DocumentType SupportedType => DocumentType.Txt;

        public Task<ConversionResult> ConvertToPdfAsync(string inputPath, string outputPath, ConversionOptions options)
        {
            return Task.Run(() =>
            {
                try
                {
                    var content = File.ReadAllText(inputPath);
                    var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                    var document = new TxtDocument(lines, options);
                    document.GeneratePdf(outputPath);

                    return new ConversionResult
                    {
                        Success = true,
                        OutputFilePath = outputPath
                    };
                }
                catch (Exception ex)
                {
                    return new ConversionResult
                    {
                        Success = false,
                        ErrorMessage = $"TXT 转 PDF 失败: {ex.Message}"
                    };
                }
            });
        }

        /// <summary>
        /// TXT 文档
        /// </summary>
        private class TxtDocument : IDocument
        {
            private readonly string[] _lines;
            private readonly ConversionOptions _options;

            public TxtDocument(string[] lines, ConversionOptions options)
            {
                _lines = lines;
                _options = options;
            }

            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

            public DocumentSettings GetSettings() => DocumentSettings.Default;

            public void Compose(IDocumentContainer container)
            {
                container
                    .Page(page =>
                    {
                        page.MarginVertical(_options.MarginTop);
                        page.MarginHorizontal(_options.MarginLeft);
                        page.DefaultTextStyle(x => x.FontFamily(_options.FontName).FontSize(_options.FontSize));

                        page.Content().Element(content =>
                        {
                            content.Column(column =>
                            {
                                foreach (var line in _lines)
                                {
                                    column.Item().Text(line);
                                }
                            });
                        });
                    });
            }
        }
    }
}

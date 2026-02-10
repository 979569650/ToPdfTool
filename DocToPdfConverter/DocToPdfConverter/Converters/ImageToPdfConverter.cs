using DocToPdfConverter.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DocToPdfConverter.Converters
{
    /// <summary>
    /// 图片转 PDF 转换器
    /// </summary>
    public class ImageToPdfConverter : IDocumentConverter
    {
        public DocumentType SupportedType => DocumentType.Image;

        public Task<ConversionResult> ConvertToPdfAsync(string inputPath, string outputPath, ConversionOptions options)
        {
            return Task.Run(() =>
            {
                try
                {
                    var document = new ImageDocument(inputPath, options);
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
                        ErrorMessage = $"图片转 PDF 失败: {ex.Message}"
                    };
                }
            });
        }

        private class ImageDocument : IDocument
        {
            private readonly string _imagePath;
            private readonly ConversionOptions _options;

            public ImageDocument(string imagePath, ConversionOptions options)
            {
                _imagePath = imagePath;
                _options = options;
            }

            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
            public DocumentSettings GetSettings() => DocumentSettings.Default;

            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.MarginTop(_options.MarginTop, Unit.Millimetre);
                    page.MarginBottom(_options.MarginBottom, Unit.Millimetre);
                    page.MarginLeft(_options.MarginLeft, Unit.Millimetre);
                    page.MarginRight(_options.MarginRight, Unit.Millimetre);

                    page.Content().Image(_imagePath).FitArea();
                });
            }
        }
    }
}
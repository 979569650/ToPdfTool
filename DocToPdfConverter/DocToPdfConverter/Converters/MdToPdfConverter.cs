using DocToPdfConverter.Models;
using Markdig;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DocToPdfConverter.Converters
{
    /// <summary>
    /// Markdown 文件转 PDF 转换器
    /// </summary>
    public class MdToPdfConverter : IDocumentConverter
    {
        public DocumentType SupportedType => DocumentType.Md;

        public Task<ConversionResult> ConvertToPdfAsync(string inputPath, string outputPath, ConversionOptions options)
        {
            return Task.Run(() =>
            {
                try
                {
                    var markdown = File.ReadAllText(inputPath);
                    var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
                    var document = Markdig.Markdown.Parse(markdown, pipeline);

                    var pdfDocument = new MarkdownDocument(document, options);
                    pdfDocument.GeneratePdf(outputPath);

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
                        ErrorMessage = $"Markdown 转 PDF 失败: {ex.Message}"
                    };
                }
            });
        }

        private class MarkdownDocument : IDocument
        {
            private readonly Markdig.Syntax.MarkdownDocument _doc;
            private readonly ConversionOptions _options;
            private readonly string _basePath;

            public MarkdownDocument(Markdig.Syntax.MarkdownDocument doc, ConversionOptions options)
            {
                _doc = doc;
                _options = options;
                // 获取输入文件的目录，用于解析相对路径的图片
                _basePath = Path.GetDirectoryName(options.InputPath) ?? string.Empty;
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
                    
                    page.DefaultTextStyle(x => x.FontFamily(_options.FontName).FontSize(_options.FontSize));

                    page.Content().Column(column =>
                    {
                        foreach (var block in _doc)
                        {
                            RenderBlock(column, block);
                        }
                    });
                });
            }

            private void RenderBlock(ColumnDescriptor column, Block block)
            {
                switch (block)
                {
                    case HeadingBlock heading:
                        RenderHeading(column, heading);
                        break;
                    case ParagraphBlock paragraph:
                        RenderParagraph(column, paragraph);
                        break;
                    case ListBlock list:
                        RenderList(column, list);
                        break;
                    case CodeBlock code:
                        RenderCode(column, code);
                        break;
                    case QuoteBlock quote:
                        RenderQuote(column, quote);
                        break;
                }
            }

            private void RenderHeading(ColumnDescriptor column, HeadingBlock heading)
            {
                var text = GetInlineText(heading.Inline);
                var size = _options.FontSize + (7 - heading.Level) * 2;
                
                column.Item().PaddingTop(10).PaddingBottom(5).Text(text).FontSize(size).Bold();
            }

            private void RenderParagraph(ColumnDescriptor column, ParagraphBlock paragraph)
            {
                // 检查段落中是否包含图片
                var images = GetImages(paragraph.Inline);
                if (images.Any())
                {
                     foreach(var image in images)
                     {
                         RenderImage(column, image);
                     }
                }
                else
                {
                    var text = GetInlineText(paragraph.Inline);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        column.Item().PaddingBottom(5).Text(text);
                    }
                }
            }

            private void RenderImage(ColumnDescriptor column, LinkInline image)
            {
                var url = image.Url;
                if (string.IsNullOrWhiteSpace(url)) return;

                // 尝试解析图片路径
                string? imagePath = null;

                if (File.Exists(url))
                {
                    imagePath = url;
                }
                else if (!string.IsNullOrEmpty(_basePath))
                {
                    var combinedPath = Path.Combine(_basePath, url);
                    if (File.Exists(combinedPath))
                    {
                        imagePath = combinedPath;
                    }
                }

                if (imagePath != null)
                {
                    try
                    {
                         column.Item().PaddingVertical(5).Image(imagePath).FitArea();
                    }
                    catch
                    {
                         column.Item().PaddingVertical(5).Text($"[Image load failed: {url}]").FontColor(Colors.Red.Medium);
                    }
                }
                else if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    try 
                    {
                        using (var client = new HttpClient())
                        {
                            var bytes = client.GetByteArrayAsync(url).Result;
                            column.Item().PaddingVertical(5).Image(bytes).FitArea();
                        }
                    }
                    catch
                    {
                         column.Item().PaddingVertical(5).Text($"[Remote image download failed: {url}]").FontColor(Colors.Red.Medium);
                    }
                }
                else
                {
                    column.Item().PaddingVertical(5).Text($"[Image not found: {url}]").FontColor(Colors.Red.Medium);
                }
            }

            private List<LinkInline> GetImages(ContainerInline? inline)
            {
                var images = new List<LinkInline>();
                if (inline == null) return images;

                foreach (var child in inline)
                {
                    if (child is LinkInline link && link.IsImage)
                    {
                        images.Add(link);
                    }
                    else if (child is ContainerInline container)
                    {
                        images.AddRange(GetImages(container));
                    }
                }
                return images;
            }

            private void RenderList(ColumnDescriptor column, ListBlock list)
            {
                foreach (var item in list)
                {
                    if (item is ListItemBlock listItem)
                    {
                        column.Item().PaddingLeft(10).Row(row =>
                        {
                            row.ConstantItem(15).Text("•");
                            row.RelativeItem().Column(c => 
                            {
                                foreach(var subBlock in listItem)
                                {
                                    RenderBlock(c, subBlock);
                                }
                            });
                        });
                    }
                }
            }

            private void RenderCode(ColumnDescriptor column, CodeBlock code)
            {
                var text = string.Empty;
                if (code is FencedCodeBlock fenced)
                {
                    text = fenced.Lines.ToString();
                }
                else 
                {
                    text = code.Lines.ToString();
                }

                column.Item()
                    .Padding(5)
                    .Background(Colors.Grey.Lighten3)
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .Text(text)
                    .FontFamily("Courier New")
                    .FontSize(_options.FontSize - 2);
            }

            private void RenderQuote(ColumnDescriptor column, QuoteBlock quote)
            {
                column.Item()
                    .PaddingLeft(10)
                    .BorderLeft(3)
                    .BorderColor(Colors.Grey.Medium)
                    .PaddingLeft(5)
                    .Column(c =>
                    {
                        foreach(var subBlock in quote)
                        {
                            RenderBlock(c, subBlock);
                        }
                    });
            }

            private string GetInlineText(ContainerInline? inline)
            {
                if (inline == null) return string.Empty;
                var text = "";
                foreach (var child in inline)
                {
                    if (child is LiteralInline literal)
                    {
                        text += literal.Content.ToString();
                    }
                    else if (child is EmphasisInline emphasis)
                    {
                         text += GetInlineText(emphasis);
                    }
                    else if (child is LinkInline link)
                    {
                        text += GetInlineText(link);
                    }
                    else if (child is ContainerInline container)
                    {
                        text += GetInlineText(container);
                    }
                }
                return text;
            }
        }
    }
}
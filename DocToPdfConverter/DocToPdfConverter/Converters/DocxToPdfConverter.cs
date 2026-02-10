using DocToPdfConverter.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using DocumentFormat.OpenXml.Packaging;
using Wordprocessing = DocumentFormat.OpenXml.Wordprocessing;
using Drawing = DocumentFormat.OpenXml.Drawing;

namespace DocToPdfConverter.Converters
{
    /// <summary>
    /// Word 文档 (.docx) 转 PDF 转换器
    /// </summary>
    public class DocxToPdfConverter : IDocumentConverter
    {
        public DocumentType SupportedType => DocumentType.Docx;

        public Task<ConversionResult> ConvertToPdfAsync(string inputPath, string outputPath, ConversionOptions options)
        {
            return Task.Run(() =>
            {
                try
                {
                    var elements = ReadDocxContent(inputPath);
                    var document = new DocxDocument(elements, options);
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
                        ErrorMessage = $"Word 文档转 PDF 失败: {ex.Message}"
                    };
                }
            });
        }

        private List<DocElement> ReadDocxContent(string filePath)
        {
            var elements = new List<DocElement>();

            using (var wordDocument = WordprocessingDocument.Open(filePath, false))
            {
                var mainPart = wordDocument.MainDocumentPart;
                var body = mainPart?.Document?.Body;
                if (body == null)
                    return elements;

                foreach (var element in body.Elements())
                {
                    // Pass mainPart carefully
                    if (mainPart == null) continue;
                    
                    var parsedElement = ParseElement(element, mainPart);
                    if (parsedElement != null)
                    {
                        elements.Add(parsedElement);
                    }
                }
            }

            return elements;
        }

        private DocElement? ParseElement(DocumentFormat.OpenXml.OpenXmlElement element, MainDocumentPart mainPart)
        {
            if (element is Wordprocessing.Paragraph paragraph)
            {
                return ParseParagraph(paragraph, mainPart);
            }
            else if (element is Wordprocessing.Table table)
            {
                return ParseTable(table, mainPart);
            }
            return null;
        }

        private DocElement? ParseParagraph(Wordprocessing.Paragraph paragraph, MainDocumentPart mainPart)
        {
            // Check for images
            var drawings = paragraph.Descendants<Wordprocessing.Drawing>();
            if (drawings.Any())
            {
                foreach (var drawing in drawings)
                {
                    var blip = drawing.Descendants<Drawing.Blip>().FirstOrDefault();
                    if (blip != null && blip.Embed != null && blip.Embed.Value != null)
                    {
                        var imagePart = mainPart.GetPartById(blip.Embed.Value) as ImagePart;
                        if (imagePart != null)
                        {
                            using (var stream = imagePart.GetStream())
                            using (var ms = new MemoryStream())
                            {
                                stream.CopyTo(ms);
                                return new ImageElement { ImageData = ms.ToArray() };
                            }
                        }
                    }
                }
            }

            var text = paragraph.InnerText?.Trim();
            if (string.IsNullOrEmpty(text))
                return null;

            var pElem = new ParagraphElement
            {
                Text = text
            };

            // Parse Properties
            if (paragraph.ParagraphProperties != null)
            {
                var props = paragraph.ParagraphProperties;
                
                // Alignment
                if (props.Justification?.Val != null)
                {
                    // Handle alignment
                    if (props.Justification.Val.Value == Wordprocessing.JustificationValues.Center)
                        pElem.Alignment = QuestPDF.Infrastructure.HorizontalAlignment.Center;
                    else if (props.Justification.Val.Value == Wordprocessing.JustificationValues.Right)
                        pElem.Alignment = QuestPDF.Infrastructure.HorizontalAlignment.Right;
                    else if (props.Justification.Val.Value == Wordprocessing.JustificationValues.Both || 
                             props.Justification.Val.Value == Wordprocessing.JustificationValues.Distribute)
                    {
                        pElem.Alignment = QuestPDF.Infrastructure.HorizontalAlignment.Left;
                        pElem.IsJustified = true;
                    }
                    else
                        pElem.Alignment = QuestPDF.Infrastructure.HorizontalAlignment.Left;
                }

                // Heading Style
                var styleId = props.ParagraphStyleId?.Val?.Value;
                if (!string.IsNullOrEmpty(styleId) && styleId.StartsWith("Heading", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(styleId.Substring(7), out int level))
                    {
                        pElem.HeadingLevel = level;
                    }
                }
            }

            // Check for run properties (Bold, Italic, Size)
            var runs = paragraph.Descendants<Wordprocessing.Run>();
            if (runs.Any())
            {
                pElem.IsBold = runs.Any(r => r.RunProperties?.Bold != null);
                pElem.IsItalic = runs.Any(r => r.RunProperties?.Italic != null);
            }

            return pElem;
        }

        private TableElement ParseTable(Wordprocessing.Table table, MainDocumentPart mainPart)
        {
            var tableElem = new TableElement();

            foreach (var row in table.Elements<Wordprocessing.TableRow>())
            {
                var rowElem = new TableRow();
                foreach (var cell in row.Elements<Wordprocessing.TableCell>())
                {
                    var cellElem = new TableCell();
                    foreach (var element in cell.Elements())
                    {
                        var parsed = ParseElement(element, mainPart);
                        if (parsed != null)
                        {
                            cellElem.Elements.Add(parsed);
                        }
                    }
                    rowElem.Cells.Add(cellElem);
                }
                tableElem.Rows.Add(rowElem);
            }

            return tableElem;
        }

        // --- Data Models ---

        private abstract class DocElement { }

        private class ParagraphElement : DocElement
        {
            public string Text { get; set; } = string.Empty;
            public QuestPDF.Infrastructure.HorizontalAlignment Alignment { get; set; } = QuestPDF.Infrastructure.HorizontalAlignment.Left;
            public bool IsJustified { get; set; }
            public int HeadingLevel { get; set; } = 0; // 0 = Body, 1-6 = Heading
            public bool IsBold { get; set; }
            public bool IsItalic { get; set; }
        }

        private class ImageElement : DocElement
        {
            public byte[] ImageData { get; set; } = Array.Empty<byte>();
        }

        private class TableElement : DocElement
        {
            public List<TableRow> Rows { get; set; } = new List<TableRow>();
        }

        private class TableRow
        {
            public List<TableCell> Cells { get; set; } = new List<TableCell>();
        }

        private class TableCell
        {
            public List<DocElement> Elements { get; set; } = new List<DocElement>();
        }

        // --- PDF Generation ---

        private class DocxDocument : IDocument
        {
            private readonly List<DocElement> _elements;
            private readonly ConversionOptions _options;

            public DocxDocument(List<DocElement> elements, ConversionOptions options)
            {
                _elements = elements;
                _options = options;
            }

            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
            public DocumentSettings GetSettings() => DocumentSettings.Default;

            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.MarginVertical(_options.MarginTop);
                    page.MarginHorizontal(_options.MarginLeft);
                    page.DefaultTextStyle(x => x.FontFamily(_options.FontName).FontSize(_options.FontSize));

                    page.Content().Column(column =>
                    {
                        foreach (var element in _elements)
                        {
                            RenderElement(column.Item(), element);
                        }
                    });
                });
            }

            private void RenderElement(IContainer container, DocElement element)
            {
                switch (element)
                {
                    case ParagraphElement p:
                        RenderParagraph(container, p);
                        break;
                    case ImageElement img:
                        container.PaddingVertical(5).Image(img.ImageData).FitArea();
                        break;
                    case TableElement table:
                        RenderTable(container, table);
                        break;
                }
            }

            private void RenderParagraph(IContainer container, ParagraphElement p)
            {
                var textContainer = container.PaddingVertical(2);
                
                // Alignment
                if (p.Alignment == QuestPDF.Infrastructure.HorizontalAlignment.Center) textContainer = textContainer.AlignCenter();
                else if (p.Alignment == QuestPDF.Infrastructure.HorizontalAlignment.Right) textContainer = textContainer.AlignRight();
                else textContainer = textContainer.AlignLeft();

                textContainer.Text(text => 
                {
                    var span = text.Span(p.Text);
                    
                    // Font Styling
                    if (p.HeadingLevel > 0)
                    {
                        span.FontSize(_options.FontSize + (7 - p.HeadingLevel) * 2).Bold();
                    }
                    else
                    {
                        if (p.IsBold) span.Bold();
                        if (p.IsItalic) span.Italic();
                    }

                    if (p.IsJustified)
                    {
                        text.Justify();
                    }
                });
            }

            private void RenderTable(IContainer container, TableElement table)
            {
                container.PaddingVertical(10).Table(t =>
                {
                    t.ColumnsDefinition(c =>
                    {
                        // Auto-detect columns from first row for simplicity
                        if (table.Rows.Any())
                        {
                            var colCount = table.Rows.Max(r => r.Cells.Count);
                            for (int i = 0; i < colCount; i++)
                            {
                                c.RelativeColumn();
                            }
                        }
                    });

                    foreach (var row in table.Rows)
                    {
                        foreach (var cell in row.Cells)
                        {
                            t.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Column(col =>
                            {
                                foreach (var cellElem in cell.Elements)
                                {
                                    RenderElement(col.Item(), cellElem);
                                }
                            });
                        }
                    }
                });
            }
        }
    }
}
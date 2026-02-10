# DocToPdfConverter

## 项目简介
这是一个基于 .NET 8.0 和 WinForms 开发的文档转 PDF 工具。支持将多种格式的文档（TXT, Markdown, Word .docx, 图片）转换为 PDF 文件。工具提供了直观的图形用户界面 (GUI) 和高效的命令行模式，满足不同场景下的使用需求。

## 功能特性
- **多格式支持**: 
  - **Word (.docx)**: 完美保留文本、表格、图片、标题样式和对齐方式。
  - **Markdown (.md)**: 支持标题、列表、代码块、引用以及本地/远程图片渲染。
  - **纯文本 (.txt)**: 简单快速的文本转换。
  - **图片 (.jpg, .png)**: 直接将图片转换为 PDF 页面。
- **双模式运行**:
  - **GUI 模式**: 友好的图形界面，支持文件/目录选择、批量转换、进度条显示和实时日志。
  - **命令行模式**: 支持自动化脚本调用，适合批量处理任务。
- **自定义选项**: 支持设置页边距、字体（默认微软雅黑）、字体大小以及是否保留源文件。
- **单文件部署**: 发布为独立的 EXE 程序，无须安装，解压即用。

## 环境要求
- Windows 10/11 (x64)
- .NET 8.0 Runtime (如果使用非独立发布版本)

## 快速开始

### 1. GUI 模式
直接双击运行 `DocToPdfConverter.exe`。
1. 选择输入文件或包含文档的目录。
2. (可选) 选择输出目录，默认与源文件同目录。
3. 调整转换选项（如页边距、字体）。
4. 点击“开始转换”按钮。

### 2. 命令行模式
在终端中运行 `DocToPdfConverter.exe` 并带上参数：

```bash
# 转换单个文件
DocToPdfConverter.exe -i "input.docx" -o "output.pdf"

# 批量转换目录
DocToPdfConverter.exe -i "docs/" -o "pdfs/" --recursive

# 查看帮助
DocToPdfConverter.exe --help
```

## 开发构建
1. 确保安装 .NET 8.0 SDK。
2. 克隆项目代码。
3. 运行构建命令：
   ```bash
   dotnet build
   ```
4. 发布单文件程序：
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
   ```

## 依赖库
- **QuestPDF**: 用于生成 PDF 文档。
- **DocumentFormat.OpenXml**: 用于解析 Word (.docx) 文档。
- **Markdig**: 用于解析 Markdown 文档。
- **CommandLineParser**: 用于解析命令行参数。

## 许可证
本项目采用 MIT 许可证。注意：本项目使用的 QuestPDF 库在生成 PDF 时可能会显示水印（社区版许可证），如需用于商业用途请参考 QuestPDF 的许可协议。

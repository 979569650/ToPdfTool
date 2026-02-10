using DocToPdfConverter.Models;
using DocToPdfConverter.Services;
using DocToPdfConverter.Converters;

namespace DocToPdfConverter
{
    public partial class MainForm : Form
    {
        private readonly DocumentConversionService _conversionService;
        private readonly ConversionOptions _options;
        private CancellationTokenSource? _cancellationTokenSource;
        private int _totalFiles = 0;
        private int _completedFiles = 0;
        private int _failedFiles = 0;

        public MainForm()
        {
            _conversionService = new DocumentConversionService();
            _options = new ConversionOptions();

            // 初始化 UI
            InitializeControls();
        }

        private void InitializeControls()
        {
            // 窗体属性
            this.Text = "文档转 PDF 工具 v1.0";
            this.Size = new Size(800, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // 标题
            var titleLabel = new Label
            {
                Text = "文档转 PDF 工具",
                Font = new Font("Microsoft YaHei UI", 18, FontStyle.Bold),
                Location = new Point(300, 20),
                AutoSize = true
            };
            this.Controls.Add(titleLabel);

            // 支持格式说明
            var formatLabel = new Label
            {
                Text = "支持格式: TXT, MD, DOCX, RTF, JPG, PNG",
                Font = new Font("Microsoft YaHei UI", 10),
                Location = new Point(310, 55),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            this.Controls.Add(formatLabel);

            // 输入文件区域
            CreateFileSelectionArea();

            // 选项区域
            CreateOptionsArea();

            // 操作按钮区域
            CreateButtonsArea();

            // 进度区域
            CreateProgressArea();

            // 日志区域
            CreateLogArea();
        }

        private void CreateFileSelectionArea()
        {
            // 输入文件/目录
            var inputFileLabel = new Label
            {
                Text = "输入文件/目录:",
                Location = new Point(50, 100),
                AutoSize = true
            };
            this.Controls.Add(inputFileLabel);

            var inputTextBox = new TextBox
            {
                Name = "InputTextBox",
                Location = new Point(50, 125),
                Size = new Size(550, 25),
                PlaceholderText = "选择要转换的文件或目录"
            };
            this.Controls.Add(inputTextBox);

            var inputBrowseButton = new Button
            {
                Text = "浏览...",
                Name = "InputBrowseButton",
                Location = new Point(610, 123),
                Size = new Size(100, 28)
            };
            inputBrowseButton.Click += InputBrowseButton_Click;
            this.Controls.Add(inputBrowseButton);

            // 输出目录
            var outputLabel = new Label
            {
                Text = "输出目录 (可选):",
                Location = new Point(50, 165),
                AutoSize = true
            };
            this.Controls.Add(outputLabel);

            var outputTextBox = new TextBox
            {
                Name = "OutputTextBox",
                Location = new Point(50, 190),
                Size = new Size(550, 25),
                PlaceholderText = "留空则与输入文件同目录"
            };
            this.Controls.Add(outputTextBox);

            var outputBrowseButton = new Button
            {
                Text = "浏览...",
                Name = "OutputBrowseButton",
                Location = new Point(610, 188),
                Size = new Size(100, 28)
            };
            outputBrowseButton.Click += OutputBrowseButton_Click;
            this.Controls.Add(outputBrowseButton);
        }

        private void CreateOptionsArea()
        {
            var groupBox = new GroupBox
            {
                Text = "转换选项",
                Location = new Point(50, 235),
                Size = new Size(660, 100)
            };
            this.Controls.Add(groupBox);

            // 删除源文件
            var deleteSourceCheckBox = new CheckBox
            {
                Text = "转换后删除源文件",
                Name = "DeleteSourceCheckBox",
                Location = new Point(20, 25),
                AutoSize = true
            };
            groupBox.Controls.Add(deleteSourceCheckBox);

            // 递归处理子目录
            var recursiveCheckBox = new CheckBox
            {
                Text = "递归处理子目录",
                Name = "RecursiveCheckBox",
                Location = new Point(20, 55),
                AutoSize = true
            };
            groupBox.Controls.Add(recursiveCheckBox);

            // 页边距
            var marginLabel = new Label
            {
                Text = "页边距 (mm):",
                Location = new Point(300, 27),
                AutoSize = true
            };
            groupBox.Controls.Add(marginLabel);

            var marginNumericUpDown = new NumericUpDown
            {
                Name = "MarginNumericUpDown",
                Location = new Point(400, 25),
                Size = new Size(80, 25),
                Minimum = 0,
                Maximum = 100,
                Value = 20
            };
            groupBox.Controls.Add(marginNumericUpDown);

            // 字体
            var fontLabel = new Label
            {
                Text = "字体:",
                Location = new Point(300, 57),
                AutoSize = true
            };
            groupBox.Controls.Add(fontLabel);

            var fontComboBox = new ComboBox
            {
                Name = "FontComboBox",
                Location = new Point(350, 55),
                Size = new Size(130, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            fontComboBox.Items.AddRange(new[] { "Arial", "Microsoft YaHei", "SimSun", "SimHei", "KaiTi", "FangSong" });
            fontComboBox.SelectedIndex = 1; // Default to Microsoft YaHei
            groupBox.Controls.Add(fontComboBox);

            // 字体大小
            var fontSizeLabel = new Label
            {
                Text = "大小:",
                Location = new Point(500, 57),
                AutoSize = true
            };
            groupBox.Controls.Add(fontSizeLabel);

            var fontSizeNumericUpDown = new NumericUpDown
            {
                Name = "FontSizeNumericUpDown",
                Location = new Point(540, 55),
                Size = new Size(70, 25),
                Minimum = 8,
                Maximum = 72,
                Value = 12
            };
            groupBox.Controls.Add(fontSizeNumericUpDown);
        }

        private void CreateButtonsArea()
        {
            var yPosition = 355;

            var convertButton = new Button
            {
                Text = "开始转换",
                Name = "ConvertButton",
                Location = new Point(50, yPosition),
                Size = new Size(150, 40),
                Font = new Font("Microsoft YaHei UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            convertButton.FlatAppearance.BorderSize = 0;
            convertButton.Click += ConvertButton_Click;
            this.Controls.Add(convertButton);

            var cancelButton = new Button
            {
                Text = "取消",
                Name = "CancelButton",
                Location = new Point(220, yPosition),
                Size = new Size(100, 40),
                Enabled = false
            };
            cancelButton.Click += CancelButton_Click;
            this.Controls.Add(cancelButton);

            var clearLogButton = new Button
            {
                Text = "清空日志",
                Name = "ClearLogButton",
                Location = new Point(610, yPosition),
                Size = new Size(100, 40)
            };
            clearLogButton.Click += ClearLogButton_Click;
            this.Controls.Add(clearLogButton);
        }

        private void CreateProgressArea()
        {
            var progressBar = new ProgressBar
            {
                Name = "ProgressBar",
                Location = new Point(50, 410),
                Size = new Size(660, 25),
                Style = ProgressBarStyle.Continuous
            };
            this.Controls.Add(progressBar);

            var statusLabel = new Label
            {
                Name = "StatusLabel",
                Text = "就绪",
                Location = new Point(50, 440),
                Size = new Size(660, 20),
                ForeColor = Color.Gray
            };
            this.Controls.Add(statusLabel);
        }

        private void CreateLogArea()
        {
            var logLabel = new Label
            {
                Text = "转换日志:",
                Location = new Point(50, 470),
                AutoSize = true
            };
            this.Controls.Add(logLabel);

            var logTextBox = new RichTextBox
            {
                Name = "LogTextBox",
                Location = new Point(50, 495),
                Size = new Size(660, 180),
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.White
            };
            this.Controls.Add(logTextBox);
        }

        private void InputBrowseButton_Click(object? sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "所有支持的格式|*.txt;*.md;*.docx;*.rtf|文本文件 (*.txt)|*.txt|Markdown 文件 (*.md)|*.md|Word 文档 (*.docx)|*.docx|富文本格式 (*.rtf)|*.rtf|所有文件 (*.*)|*.*";
                dialog.Multiselect = false;

                using (var folderDialog = new FolderBrowserDialog())
                {
                    folderDialog.Description = "选择输入目录";

                    var result = MessageBox.Show(
                        "选择单个文件还是整个目录?",
                        "选择输入",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button1,
                        0,
                        "文件",
                        "目录");

                    if (result == DialogResult.Yes)
                    {
                        if (dialog.ShowDialog(this) == DialogResult.OK)
                        {
                            GetTextBox("InputTextBox").Text = dialog.FileName;
                        }
                    }
                    else if (result == DialogResult.No)
                    {
                        if (folderDialog.ShowDialog(this) == DialogResult.OK)
                        {
                            GetTextBox("InputTextBox").Text = folderDialog.SelectedPath;
                        }
                    }
                }
            }
        }

        private void OutputBrowseButton_Click(object? sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择输出目录";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    GetTextBox("OutputTextBox").Text = dialog.SelectedPath;
                }
            }
        }

        private TextBox GetTextBox(string name)
        {
            return this.Controls.OfType<TextBox>().FirstOrDefault(t => t.Name == name)
                ?? throw new InvalidOperationException($"TextBox '{name}' not found");
        }

        private CheckBox GetCheckBox(string name)
        {
            return this.Controls.OfType<GroupBox>()
                .SelectMany(g => g.Controls.OfType<CheckBox>())
                .FirstOrDefault(c => c.Name == name)
                ?? throw new InvalidOperationException($"CheckBox '{name}' not found");
        }

        private NumericUpDown GetNumericUpDown(string name)
        {
            return this.Controls.OfType<GroupBox>()
                .SelectMany(g => g.Controls.OfType<NumericUpDown>())
                .FirstOrDefault(c => c.Name == name)
                ?? throw new InvalidOperationException($"NumericUpDown '{name}' not found");
        }

        private ComboBox GetComboBox(string name)
        {
            return this.Controls.OfType<GroupBox>()
                .SelectMany(g => g.Controls.OfType<ComboBox>())
                .FirstOrDefault(c => c.Name == name)
                ?? throw new InvalidOperationException($"ComboBox '{name}' not found");
        }

        private ProgressBar GetProgressBar()
        {
            return this.Controls.OfType<ProgressBar>().FirstOrDefault()
                ?? throw new InvalidOperationException("ProgressBar not found");
        }

        private RichTextBox GetLogTextBox()
        {
            return this.Controls.OfType<RichTextBox>().FirstOrDefault()
                ?? throw new InvalidOperationException("LogTextBox not found");
        }

        private Label GetStatusLabel()
        {
            return this.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "StatusLabel")
                ?? throw new InvalidOperationException("StatusLabel not found");
        }

        private async void ConvertButton_Click(object? sender, EventArgs e)
        {
            var inputPath = GetTextBox("InputTextBox").Text;
            if (string.IsNullOrWhiteSpace(inputPath))
            {
                MessageBox.Show("请选择输入文件或目录!", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(inputPath) && !Directory.Exists(inputPath))
            {
                MessageBox.Show("输入路径不存在!", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 更新选项
            _options.OutputPath = GetTextBox("OutputTextBox").Text;
            _options.DeleteSourceFile = GetCheckBox("DeleteSourceCheckBox").Checked;
            _options.MarginTop = (float)GetNumericUpDown("MarginNumericUpDown").Value;
            _options.MarginBottom = (float)GetNumericUpDown("MarginNumericUpDown").Value;
            _options.MarginLeft = (float)GetNumericUpDown("MarginNumericUpDown").Value;
            _options.MarginRight = (float)GetNumericUpDown("MarginNumericUpDown").Value;
            _options.FontName = GetComboBox("FontComboBox").Text;
            _options.FontSize = (float)GetNumericUpDown("FontSizeNumericUpDown").Value;

            // 更新 UI 状态
            _cancellationTokenSource = new CancellationTokenSource();
            _totalFiles = 0;
            _completedFiles = 0;
            _failedFiles = 0;

            this.Controls.OfType<Button>().First(b => b.Name == "ConvertButton").Enabled = false;
            this.Controls.OfType<Button>().First(b => b.Name == "CancelButton").Enabled = true;

            GetProgressBar().Value = 0;
            GetProgressBar().Style = ProgressBarStyle.Continuous;

            AddLog("开始转换...");

            try
            {
                List<string> filesToConvert;

                if (File.Exists(inputPath))
                {
                    filesToConvert = new List<string> { inputPath };
                    _totalFiles = 1;
                }
                else
                {
                    var recursive = GetCheckBox("RecursiveCheckBox").Checked;
                    var searchOption = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                    var allFiles = Directory.GetFiles(inputPath, "*.*", searchOption);
                    filesToConvert = allFiles.Where(f =>
                    {
                        var docType = Converters.ConverterFactory.GetDocumentType(f);
                        return docType != Models.DocumentType.Unknown;
                    }).ToList();
                    _totalFiles = filesToConvert.Count;
                }

                AddLog($"共 {_totalFiles} 个文件待转换");

                foreach (var file in filesToConvert)
                {
                    if (_cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        AddLog("转换已取消");
                        break;
                    }

                    var fileName = Path.GetFileName(file);
                    GetStatusLabel().Text = $"正在转换: {fileName}";
                    AddLog($"转换中: {fileName}");

                    var result = await _conversionService.ConvertAsync(file, _options);

                    if (result.Success)
                    {
                        _completedFiles++;
                        AddLog($"成功: {fileName} -> {Path.GetFileName(result.OutputFilePath)}");
                    }
                    else
                    {
                        _failedFiles++;
                        AddLog($"失败: {fileName} - {result.ErrorMessage}", isError: true);
                    }

                    UpdateProgress();
                }

                GetStatusLabel().Text = $"转换完成: 成功 {_completedFiles} 个, 失败 {_failedFiles} 个";
                AddLog($"转换完成! 成功: {_completedFiles}, 失败: {_failedFiles}");

                if (_failedFiles > 0)
                {
                    MessageBox.Show($"转换完成，但有 {_failedFiles} 个文件失败。请查看日志。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"转换完成! 共 {_completedFiles} 个文件。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                AddLog($"错误: {ex.Message}", isError: true);
                MessageBox.Show($"转换过程中发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Controls.OfType<Button>().First(b => b.Name == "ConvertButton").Enabled = true;
                this.Controls.OfType<Button>().First(b => b.Name == "CancelButton").Enabled = false;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = null;
            }
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            AddLog("正在取消...");
        }

        private void ClearLogButton_Click(object? sender, EventArgs e)
        {
            GetLogTextBox().Clear();
        }

        private void UpdateProgress()
        {
            if (_totalFiles > 0)
            {
                var progress = (int)((double)_completedFiles / _totalFiles * 100);
                GetProgressBar().Value = Math.Min(progress, 100);
            }
        }

        private void AddLog(string message, bool isError = false)
        {
            var logTextBox = GetLogTextBox();
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var logLine = $"[{timestamp}] {message}{Environment.NewLine}";

            logTextBox.AppendText(logLine);
            logTextBox.ScrollToCaret();

            if (isError)
            {
                var start = logTextBox.TextLength - logLine.Length;
                logTextBox.Select(start, logLine.Length);
                logTextBox.SelectionColor = Color.Red;
            }
        }

        protected override void Dispose(bool disposing)
        {
            _cancellationTokenSource?.Dispose();
            base.Dispose(disposing);
        }
    }
}

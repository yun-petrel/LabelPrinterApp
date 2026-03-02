using LabelPrinterApp.Dialogs;
using LabelPrinterApp.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Drawing.Imaging;
using System.Drawing.Printing;

namespace LabelPrinterApp
{
    public partial class Form1 : Form
    {
        private LabelLayout? _currentLayout;
        private List<LabelLayout> _availableLayouts = new();
        private bool _isRefreshingElementProperties;
        private bool _isSyncingElementSelection;
        
        // 
        private bool _isEditMode = false;
        private string? _currentLayoutName = null;
        private IElement? _selectedElement = null;
        private PrintDocument? _printDocument;
        private PrintDialog? _printDialog;
        private PrintPreviewDialog? _printPreviewDialog;
        private PageSetupDialog? _pageSetupDialog;
        private const string UiStateFilePath = "ui-state.json";
        private const string AppIconPath = "Assets\\app.ico";
        private const string LayoutsFolderName = "Layouts";
        private const string ReadmeFileName = "README.md";
        private int? _pendingMainSplitterDistance;
        private int? _pendingPreviewSplitterDistance;
        private int? _pendingParametersFirstColumnWidth;
        private int? _pendingPropertiesFirstColumnWidth;
        private int? _pendingPropertiesSecondColumnWidth;

        private sealed class UiState
        {
            public int MainSplitterDistance { get; set; }
            public int PreviewSplitterDistance { get; set; }
            public int WindowLeft { get; set; }
            public int WindowTop { get; set; }
            public int WindowWidth { get; set; }
            public int WindowHeight { get; set; }
            public FormWindowState WindowState { get; set; }
            public int ParametersFirstColumnWidth { get; set; }
            public int PropertiesFirstColumnWidth { get; set; }
            public int PropertiesSecondColumnWidth { get; set; }
        }

        public Form1()
        {
            InitializeComponent();
            WireUpEvents();

            ApplyFormIcon();
            FormClosing += Form1_FormClosing;
            Shown += Form1_Shown;

            LoadUiState();

            labelLayoutControl.SelectedElementChanged += LabelLayoutControl_SelectedElementChanged;
            labelLayoutControl.SelectedElementGeometryChanged += LabelLayoutControl_SelectedElementGeometryChanged;
            propertiesDataGridView.CurrentCellDirtyStateChanged += PropertiesDataGridView_CurrentCellDirtyStateChanged;
            InitializePrinting();
            
            LoadLayouts();
            UpdateLayoutFileComboBox();
                       
            UpdateLayoutControlsState();
        }

        private void WireUpEvents()
        {
            // 菜单事件
            newLayoutToolStripMenuItem.Click -= NewLayoutToolStripMenuItem_Click;
            newLayoutToolStripMenuItem.Click += NewLayoutToolStripMenuItem_Click;
            openLayoutToolStripMenuItem.Click -= OpenLayoutToolStripMenuItem_Click;
            openLayoutToolStripMenuItem.Click += OpenLayoutToolStripMenuItem_Click;
            saveLayoutToolStripMenuItem.Click -= SaveLayoutToolStripMenuItem_Click;
            saveLayoutToolStripMenuItem.Click += SaveLayoutToolStripMenuItem_Click;
            saveAsToolStripMenuItem.Click -= SaveAsToolStripMenuItem_Click;
            saveAsToolStripMenuItem.Click += SaveAsToolStripMenuItem_Click;
            editLayoutToolStripMenuItem.Click -= EditLayoutToolStripMenuItem_Click;
            editLayoutToolStripMenuItem.Click += EditLayoutToolStripMenuItem_Click;
            exitToolStripMenuItem.Click -= ExitToolStripMenuItem_Click;
            exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;

            printPreviewToolStripMenuItem.Click -= PrintPreviewToolStripMenuItem_Click;
            printPreviewToolStripMenuItem.Click += PrintPreviewToolStripMenuItem_Click;
            printSettingsToolStripMenuItem.Click -= PrintSettingsToolStripMenuItem_Click;
            printSettingsToolStripMenuItem.Click += PrintSettingsToolStripMenuItem_Click;
            pageSetupToolStripMenuItem.Click -= PageSetupToolStripMenuItem_Click;
            pageSetupToolStripMenuItem.Click += PageSetupToolStripMenuItem_Click;
            saveImageToolStripMenuItem.Click -= SaveImageToolStripMenuItem_Click;
            saveImageToolStripMenuItem.Click += SaveImageToolStripMenuItem_Click;
            printToolStripMenuItem1.Click -= PrintToolStripMenuItem1_Click;
            printToolStripMenuItem1.Click += PrintToolStripMenuItem1_Click;

            readmeToolStripMenuItem.Click -= ReadmeToolStripMenuItem_Click;
            readmeToolStripMenuItem.Click += ReadmeToolStripMenuItem_Click;
            aboutToolStripMenuItem.Click -= AboutToolStripMenuItem_Click;
            aboutToolStripMenuItem.Click += AboutToolStripMenuItem_Click;

            // 工具栏事件
            addTextButton.Click -= AddTextButton_Click;
            addTextButton.Click += AddTextButton_Click;
            addMutilineButton.Click -= AddMutilineButton_Click;
            addMutilineButton.Click += AddMutilineButton_Click;
            addImageButton.Click -= AddImageButton_Click;
            addImageButton.Click += AddImageButton_Click;
            addBarcodeButton.Click -= AddBarcodeButton_Click;
            addBarcodeButton.Click += AddBarcodeButton_Click;
            addQrCodeButton.Click -= AddQrCodeButton_Click;
            addQrCodeButton.Click += AddQrCodeButton_Click;
            addRectangleButton.Click -= AddRectangleButton_Click;
            addRectangleButton.Click += AddRectangleButton_Click;
            addLineButton.Click -= AddLineButton_Click;
            addLineButton.Click += AddLineButton_Click;
            deleteElementButton.Click -= DeleteElementButton_Click;
            deleteElementButton.Click += DeleteElementButton_Click;

            // UI控件事件
            layoutFileComboBox.SelectedIndexChanged -= LayoutFileComboBox_SelectedIndexChanged;
            layoutFileComboBox.SelectedIndexChanged += LayoutFileComboBox_SelectedIndexChanged;
            elementSelectorComboBox.SelectedIndexChanged -= ElementSelectorComboBox_SelectedIndexChanged;
            elementSelectorComboBox.SelectedIndexChanged += ElementSelectorComboBox_SelectedIndexChanged;
            widthNumeric.ValueChanged -= WidthNumeric_ValueChanged;
            widthNumeric.ValueChanged += WidthNumeric_ValueChanged;
            heightNumeric.ValueChanged -= HeightNumeric_ValueChanged;
            heightNumeric.ValueChanged += HeightNumeric_ValueChanged;
            parametersDataGridView.CellValueChanged -= ParametersDataGridView_CellValueChanged;
            parametersDataGridView.CellValueChanged += ParametersDataGridView_CellValueChanged;
            propertiesDataGridView.CellValueChanged -= PropertiesDataGridView_CellValueChanged;
            propertiesDataGridView.CellValueChanged += PropertiesDataGridView_CellValueChanged;
            button1.Click -= ScaleLayoutButton_Click;
            button1.Click += ScaleLayoutButton_Click;
            button2.Click -= DeleteSelectedLayoutButton_Click;
            button2.Click += DeleteSelectedLayoutButton_Click;
        }

        private static string GetAppPath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        private static string GetLayoutsDirectory()
        {
            return GetAppPath(LayoutsFolderName);
        }

        private void ApplyFormIcon()
        {
            try
            {
                var iconPath = GetAppPath(AppIconPath);
                if (File.Exists(iconPath))
                {
                    Icon = new Icon(iconPath);
                }
            }
            catch
            {
                // 忽略图标加载异常，避免影响主流程
            }
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            ApplyPendingSplitterDistances();
            ApplyPendingGridColumnWidths();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SaveUiState();
        }

        private void LoadUiState()
        {
            try
            {
                var uiStatePath = GetAppPath(UiStateFilePath);
                if (!File.Exists(uiStatePath))
                    return;

                var json = File.ReadAllText(uiStatePath);
                var state = JsonConvert.DeserializeObject<UiState>(json);
                if (state == null)
                    return;

                if (state.WindowWidth > 0 && state.WindowHeight > 0)
                {
                    StartPosition = FormStartPosition.Manual;
                    Bounds = new Rectangle(state.WindowLeft, state.WindowTop, state.WindowWidth, state.WindowHeight);
                }

                WindowState = state.WindowState;
                _pendingMainSplitterDistance = state.MainSplitterDistance;
                _pendingPreviewSplitterDistance = state.PreviewSplitterDistance;
                _pendingParametersFirstColumnWidth = state.ParametersFirstColumnWidth;
                _pendingPropertiesFirstColumnWidth = state.PropertiesFirstColumnWidth;
                _pendingPropertiesSecondColumnWidth = state.PropertiesSecondColumnWidth;
            }
            catch
            {
                // 忽略状态文件读取异常，避免影响启动
            }
        }

        private void SaveUiState()
        {
            try
            {
                var uiStatePath = GetAppPath(UiStateFilePath);
                var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
                var state = new UiState
                {
                    MainSplitterDistance = splitContainer.SplitterDistance,
                    PreviewSplitterDistance = previewSplitContainer.SplitterDistance,
                    WindowLeft = bounds.Left,
                    WindowTop = bounds.Top,
                    WindowWidth = bounds.Width,
                    WindowHeight = bounds.Height,
                    WindowState = WindowState,
                    ParametersFirstColumnWidth = GetColumnWidth(parametersDataGridView, 0),
                    PropertiesFirstColumnWidth = GetColumnWidth(propertiesDataGridView, 0),
                    PropertiesSecondColumnWidth = GetColumnWidth(propertiesDataGridView, 1)
                };

                var json = JsonConvert.SerializeObject(state, Formatting.Indented);

                File.WriteAllText(uiStatePath, json);
            }
            catch
            {
                // 忽略状态文件写入异常，避免阻止程序关闭
            }
        }

        private void ApplyPendingSplitterDistances()
        {
            if (_pendingMainSplitterDistance.HasValue)
            {
                splitContainer.SplitterDistance = ClampSplitterDistance(splitContainer, _pendingMainSplitterDistance.Value);
            }

            if (_pendingPreviewSplitterDistance.HasValue)
            {
                previewSplitContainer.SplitterDistance = ClampSplitterDistance(previewSplitContainer, _pendingPreviewSplitterDistance.Value);
            }

            _pendingMainSplitterDistance = null;
            _pendingPreviewSplitterDistance = null;
        }

        private void ApplyPendingGridColumnWidths()
        {
            SetColumnWidth(parametersDataGridView, 0, _pendingParametersFirstColumnWidth);
            SetColumnWidth(propertiesDataGridView, 0, _pendingPropertiesFirstColumnWidth);
            SetColumnWidth(propertiesDataGridView, 1, _pendingPropertiesSecondColumnWidth);

            _pendingParametersFirstColumnWidth = null;
            _pendingPropertiesFirstColumnWidth = null;
            _pendingPropertiesSecondColumnWidth = null;
        }

        private static int GetColumnWidth(DataGridView grid, int index)
        {
            if (grid.Columns.Count <= index || index < 0)
                return 0;

            return grid.Columns[index].Width;
        }

        private static void SetColumnWidth(DataGridView grid, int index, int? width)
        {
            if (!width.HasValue || width.Value <= 0)
                return;

            if (grid.Columns.Count <= index || index < 0)
                return;

            var column = grid.Columns[index];
            var minWidth = Math.Max(10, column.MinimumWidth);
            column.Width = Math.Max(minWidth, width.Value);
        }

        private static int ClampSplitterDistance(SplitContainer container, int desired)
        {
            var min = container.Panel1MinSize;
            int max;

            if (container.Orientation == Orientation.Vertical)
            {
                max = container.ClientSize.Width - container.SplitterWidth - container.Panel2MinSize;
            }
            else
            {
                max = container.ClientSize.Height - container.SplitterWidth - container.Panel2MinSize;
            }

            if (max < min)
                return min;

            return Math.Max(min, Math.Min(max, desired));
        }

        private void InitializePrinting()
        {
            _printDocument = new PrintDocument();
            _printDocument.PrintPage += PrintDocument_PrintPage;

            _printDialog = new PrintDialog
            {
                UseEXDialog = false,
                Document = _printDocument
            };

            _printPreviewDialog = new PrintPreviewDialog
            {
                Document = _printDocument,
                Width = 1200,
                Height = 900
            };

            _pageSetupDialog = new PageSetupDialog
            {
                Document = _printDocument
            };
        }

        private void LoadLayouts()
        {
            try
            {
                _availableLayouts = new List<LabelLayout>();

                var layoutsDirectory = GetLayoutsDirectory();
                if (Directory.Exists(layoutsDirectory))
                {
                    var jsonFiles = Directory.GetFiles(layoutsDirectory, "*.json");
                    foreach (var file in jsonFiles)
                    {
                        try
                        {
                            var layout = LoadLayoutFromFile(file);
                            if (layout != null)
                            {
                                _availableLayouts.Add(layout);
                            }
                        }

                        catch //(Exception ex)
                        {                           
                            continue;
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入Json布局文件发生错误，错误原因: {ex.Message}", "", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private LabelLayout? LoadLayoutFromFile(string filePath)
        {
            try
            {
                var json = File.ReadAllText(filePath);
                LabelLayout? layout = null;

                try
                {
                    layout = JsonConvert.DeserializeObject<LabelLayout>(json, new JsonSerializerSettings
                    {
                        MissingMemberHandling = MissingMemberHandling.Ignore,
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    });
                }
                catch
                {
                }

                layout ??= LoadLayoutFromLegacyJson(json);

                if (layout != null)
                {
                    foreach (var element in layout.Elements)
                    {
                        if (element is BaseElement baseElement)
                        {
                            baseElement.LabelLayout = layout;
                        }
                    }
                }

                return layout;
            }
            catch
            {
                return null;
            }
        }

        private LabelLayout? LoadLayoutFromLegacyJson(string json)
        {
            try
            {
                var root = JToken.Parse(json);
                if (root.Type != JTokenType.Object)
                    return null;

                var layout = new LabelLayout
                {
                    Name = ReadString(root, "name") ?? string.Empty,
                    Description = ReadString(root, "description") ?? string.Empty,
                    Width = ReadFloat(root, "width", 100f),
                    Height = ReadFloat(root, "height", 50f),
                    MarginLeft = ReadFloat(root, "marginLeft", 0f),
                    MarginRight = ReadFloat(root, "marginRight", 0f),
                    MarginTop = ReadFloat(root, "marginTop", 0f),
                    MarginBottom = ReadFloat(root, "marginBottom", 0f),
                    Landscape = ReadBool(root, "landscape", false),
                    CreatedAt = ReadDateTime(root, "createdAt", DateTime.Now),
                    UpdatedAt = ReadDateTime(root, "updatedAt", DateTime.Now)
                };

                if (TryGetProperty(root, "dataFields", out var dataFieldsElement))
                {
                    if (dataFieldsElement.Type == JTokenType.Object)
                    {
                        foreach (var field in ((JObject)dataFieldsElement).Properties())
                        {
                            layout.DataFields[field.Name] = field.Value.Type == JTokenType.String
                                ? field.Value.Value<string>() ?? string.Empty
                                : field.Value.ToString();
                        }
                    }
                    else if (dataFieldsElement.Type == JTokenType.Array)
                    {
                        foreach (var fieldElement in dataFieldsElement.Children())
                        {
                            var key = ReadString(fieldElement, "name") ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(key))
                                continue;

                            var value = ReadString(fieldElement, "defaultValue") ?? string.Empty;
                            layout.DataFields[key] = value;
                        }
                    }
                }

                if (TryGetProperty(root, "elements", out var elementsElement) && elementsElement.Type == JTokenType.Array)
                {
                    foreach (var element in elementsElement.Children())
                    {
                        var parsed = ParseLegacyElement(element);
                        if (parsed != null)
                        {
                            parsed.LabelLayout = layout;
                            layout.Elements.Add(parsed);
                        }
                    }
                }

                return layout;
            }
            catch
            {
                return null;
            }
        }

        private IElement? ParseLegacyElement(JToken element)
        {
            var type = (ReadString(element, "type") ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(type))
            {
                type = InferElementType(element);
            }

            BaseElement? result = type.ToLowerInvariant() switch
            {
                "text" => new SingleLineElement(),
                "singleline" => new SingleLineElement(),
                "singlelineelement" => new SingleLineElement(),
                "mutiline" => new MultiLineElement(),
                "multiline" => new MultiLineElement(),
                "mutilineelement" => new MultiLineElement(),
                "multilineelement" => new MultiLineElement(),
                "image" => new ImageElement(),
                "imageelement" => new ImageElement(),
                "barcode" => new BarcodeElement(),
                "qrcode" => new QrCodeElement(),
                "rectangle" => new RectangleElement(),
                "rectanglefilled" => new RectangleFilledElement(),
                _ => null
            };

            if (result == null)
                return null;

            result.Id = ReadString(element, "id") ?? Guid.NewGuid().ToString();
            result.Name = ReadString(element, "name") ?? string.Empty;
            result.X = ReadFloat(element, "x", 0f);
            result.Y = ReadFloat(element, "y", 0f);
            result.Width = ReadFloat(element, "width", 0f);
            result.Height = ReadFloat(element, "height", 0f);
            result.Visible = ReadBool(element, "visible", true);
            result.DataField = ReadString(element, "dataField") ?? string.Empty;

            if (string.IsNullOrWhiteSpace(result.DataField))
            {
                result.DataField = ReadString(element, "content") ?? string.Empty;
            }

            switch (result)
            {
                case SingleLineElement textElement:
                    textElement.FontFamily = ReadString(element, "fontFamily") ?? textElement.FontFamily;
                    var fontStyle = ReadString(element, "fontStyle");
                    if (!string.IsNullOrWhiteSpace(fontStyle) && Enum.TryParse<FontStyle>(fontStyle, true, out var parsedStyle))
                    {
                        textElement.FontStyle = parsedStyle;
                    }
                    var fontColor = ReadString(element, "fontColor");
                    if (!string.IsNullOrWhiteSpace(fontColor))
                    {
                        textElement.FontColor = Color.FromName(fontColor);
                    }
                    break;

                case ImageElement imageElement:
                    var imagePath = ReadString(element, "imagePath");
                    if (!string.IsNullOrWhiteSpace(imagePath))
                    {
                        imageElement.DataField = imagePath;
                    }
                    break;

                case MultiLineElement mutilineElement:
                    mutilineElement.FontFamily = ReadString(element, "fontFamily") ?? mutilineElement.FontFamily;
                    var multilineFontStyle = ReadString(element, "fontStyle");
                    if (!string.IsNullOrWhiteSpace(multilineFontStyle) && Enum.TryParse<FontStyle>(multilineFontStyle, true, out var parsedMultilineStyle))
                    {
                        mutilineElement.FontStyle = parsedMultilineStyle;
                    }
                    mutilineElement.FontSize = ReadFloat(element, "fontSize", mutilineElement.FontSize);
                    mutilineElement.LineSpacing = ReadFloat(element, "lineSpacing", mutilineElement.LineSpacing);
                    var multilineColor = ReadString(element, "fontColor");
                    if (!string.IsNullOrWhiteSpace(multilineColor))
                    {
                        mutilineElement.FontColor = Color.FromName(multilineColor);
                    }
                    break;

                case BarcodeElement barcodeElement:
                    var barcodeFormat = ReadString(element, "barcodeFormat");
                    if (!string.IsNullOrWhiteSpace(barcodeFormat) && Enum.TryParse<BarcodeType>(barcodeFormat, true, out var parsedFormat))
                    {
                        barcodeElement.BarcodeFormat = parsedFormat;
                    }
                    break;

                case QrCodeElement qrCodeElement:
                    qrCodeElement.QrCodeModuleSize = ReadInt(element, "qrCodeModuleSize", qrCodeElement.QrCodeModuleSize);
                    qrCodeElement.QrCodeErrorCorrectionLevel = ReadInt(element, "qrCodeErrorCorrectionLevel", qrCodeElement.QrCodeErrorCorrectionLevel);
                    break;

                case RectangleElement rectangleElement:
                    var borderColor = ReadString(element, "borderColor");
                    if (!string.IsNullOrWhiteSpace(borderColor))
                    {
                        rectangleElement.BorderColor = Color.FromName(borderColor);
                    }
                    rectangleElement.BorderWidth = ReadFloat(element, "borderWidth", rectangleElement.BorderWidth);
                    break;

                case RectangleFilledElement filledElement:
                    var fillColor = ReadString(element, "fillColor") ?? ReadString(element, "backgroundColor");
                    if (!string.IsNullOrWhiteSpace(fillColor))
                    {
                        filledElement.FillColor = Color.FromName(fillColor);
                    }
                    break;
            }

            return result;
        }

        private static string InferElementType(JToken element)
        {
            var hasBarcodeFormat = TryGetProperty(element, "barcodeFormat", out _);
            var hasQrFields = TryGetProperty(element, "qrCodeVersion", out _) || TryGetProperty(element, "qrCodeModuleSize", out _);
            var hasMultilineFields = TryGetProperty(element, "lineSpacing", out _);
            var hasImageFields = TryGetProperty(element, "imagePath", out _) || TryGetProperty(element, "image", out _);
            var hasTextFields = TryGetProperty(element, "fontFamily", out _) || TryGetProperty(element, "fontSize", out _);
            var hasFillColor = TryGetProperty(element, "fillColor", out _);
            var hasBorder = TryGetProperty(element, "borderColor", out _) || TryGetProperty(element, "borderWidth", out _);

            if (hasImageFields)
                return "image";

            if (hasMultilineFields)
                return "multiline";

            if (hasQrFields)
                return "qrcode";

            if (hasBarcodeFormat && !hasTextFields)
                return "barcode";

            if (hasTextFields)
                return "text";

            if (hasFillColor)
                return "rectanglefilled";

            if (hasBorder)
                return "rectangle";

            return "text";
        }

        private static bool TryGetProperty(JToken element, string propertyName, out JToken value)
        {
            if (element is JObject obj)
            {
                foreach (var property in obj.Properties())
                {
                    if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        value = property.Value;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        private static string? ReadString(JToken element, string propertyName)
        {
            if (!TryGetProperty(element, propertyName, out var value))
                return null;

            return value.Type switch
            {
                JTokenType.String => value.Value<string>(),
                JTokenType.Integer => value.ToString(),
                JTokenType.Float => value.ToString(),
                JTokenType.Boolean => value.Value<bool>() ? bool.TrueString : bool.FalseString,
                _ => null
            };
        }

        private static float ReadFloat(JToken element, string propertyName, float defaultValue)
        {
            if (!TryGetProperty(element, propertyName, out var value))
                return defaultValue;

            if (value.Type == JTokenType.Integer || value.Type == JTokenType.Float)
                return value.Value<float>();

            if (value.Type == JTokenType.String &&
                float.TryParse(value.Value<string>(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            if (value.Type == JTokenType.String &&
                float.TryParse(value.Value<string>(), NumberStyles.Float, CultureInfo.CurrentCulture, out parsed))
                return parsed;

            return defaultValue;
        }

        private static int ReadInt(JToken element, string propertyName, int defaultValue)
        {
            if (!TryGetProperty(element, propertyName, out var value))
                return defaultValue;

            if (value.Type == JTokenType.Integer)
                return value.Value<int>();

            if ((value.Type == JTokenType.Float) && int.TryParse(value.ToString(), out var floatAsInt))
                return floatAsInt;

            if (value.Type == JTokenType.String && int.TryParse(value.Value<string>(), out var parsed))
                return parsed;

            return defaultValue;
        }

        private static bool ReadBool(JToken element, string propertyName, bool defaultValue)
        {
            if (!TryGetProperty(element, propertyName, out var value))
                return defaultValue;

            if (value.Type == JTokenType.Boolean)
                return value.Value<bool>();

            if (value.Type == JTokenType.String && bool.TryParse(value.Value<string>(), out var parsed))
                return parsed;

            return defaultValue;
        }

        private static DateTime ReadDateTime(JToken element, string propertyName, DateTime defaultValue)
        {
            if (!TryGetProperty(element, propertyName, out var value))
                return defaultValue;

            if (value.Type == JTokenType.Date)
                return value.Value<DateTime>();

            if (value.Type == JTokenType.String && DateTime.TryParse(value.Value<string>(), out var parsed))
                return parsed;

            return defaultValue;
        }
                    

        private string GetDefaultValue(string dataType)
        {
            return dataType.ToLower() switch
            {
                "number" => "0",
                "date" => DateTime.Now.ToString("yyyy-MM-dd"),
                "boolean" => "false",
                _ => ""
            };
        }

        private void UpdateLayoutFileComboBox()
        {
            layoutFileComboBox.Items.Clear();
            layoutFileComboBox.Items.Add("(无)");  

            var layoutsDirectory = GetLayoutsDirectory();
            if (Directory.Exists(layoutsDirectory))
            {
                var jsonFiles = Directory.GetFiles(layoutsDirectory, "*.json");
                foreach (var file in jsonFiles)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    layoutFileComboBox.Items.Add(fileName);
                }
            }
            
            if (layoutFileComboBox.Items.Count > 0)
                layoutFileComboBox.SelectedIndex = 0;
        }

        private void UpdatePreview()
        {
            if (_currentLayout == null || labelLayoutControl == null)
                return;

            try
            {
                labelLayoutControl.labelLayout = _currentLayout;
                labelLayoutControl.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刷新标签预览图片失败，原因: {ex.Message}", "预览失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateElementProperties(IElement? element)
        {
            if (element == null)
                return;

            _isRefreshingElementProperties = true;
            try
            {
                propertiesDataGridView.Rows.Clear();

                //
                propertiesDataGridView.Rows.Add("ID", element.Id, "");
                propertiesDataGridView.Rows.Add("Name", element.Name, "");
                propertiesDataGridView.Rows.Add("X", element.X.ToString("F2"), "");
                propertiesDataGridView.Rows.Add("Y", element.Y.ToString("F2"), "");
                propertiesDataGridView.Rows.Add("Width", element.Width.ToString("F2"), "");
                propertiesDataGridView.Rows.Add("Height", element.Height.ToString("F2"), "");
                propertiesDataGridView.Rows.Add("DataField", element.DataField, ResolveDataFieldValue(element.DataField));
                var visibleRow = propertiesDataGridView.Rows.Add("Visible", element.Visible.ToString(), "");
                SetPropertyDropdown(visibleRow, new[] { bool.TrueString, bool.FalseString }, element.Visible.ToString());

                //
                if (element is SingleLineElement textElement)
                {
                    propertiesDataGridView.Rows.Add("FontFamily", textElement.FontFamily, "");
                    var fontStyleRow = propertiesDataGridView.Rows.Add("FontStyle", textElement.FontStyle.ToString(), "");
                    SetPropertyDropdown(fontStyleRow, Enum.GetNames(typeof(FontStyle)).Cast<string>(), textElement.FontStyle.ToString());
                    propertiesDataGridView.Rows.Add("FontColor", textElement.FontColor.ToString(), "");
                }
                else if (element is MultiLineElement multilineElement)
                {
                    propertiesDataGridView.Rows.Add("FontFamily", multilineElement.FontFamily, "");
                    var fontStyleRow = propertiesDataGridView.Rows.Add("FontStyle", multilineElement.FontStyle.ToString(), "");
                    SetPropertyDropdown(fontStyleRow, Enum.GetNames(typeof(FontStyle)).Cast<string>(), multilineElement.FontStyle.ToString());
                    propertiesDataGridView.Rows.Add("FontSize", multilineElement.FontSize.ToString("F1"), "");
                    propertiesDataGridView.Rows.Add("LineSpacing", multilineElement.LineSpacing.ToString("F1"), "");
                    propertiesDataGridView.Rows.Add("FontColor", multilineElement.FontColor.ToString(), "");
                }
                else if (element is BarcodeElement barcodeElement)
                {
                    var barcodeFormatRow = propertiesDataGridView.Rows.Add("BarcodeFormat", barcodeElement.BarcodeFormat.ToString(), "");
                    SetPropertyDropdown(barcodeFormatRow, Enum.GetNames(typeof(BarcodeType)).Cast<string>(), barcodeElement.BarcodeFormat.ToString());
                }
                else if (element is QrCodeElement qrCodeElement)
                {
                    propertiesDataGridView.Rows.Add("QrCodeModuleSize", qrCodeElement.QrCodeModuleSize.ToString(), "");
                    var qrEcRow = propertiesDataGridView.Rows.Add("QrCodeErrorCorrectionLevel", qrCodeElement.QrCodeErrorCorrectionLevel.ToString(), "");
                    SetPropertyDropdown(qrEcRow, new[] { "0", "1", "2", "3" }, qrCodeElement.QrCodeErrorCorrectionLevel.ToString());
                }
                else if (element is RectangleElement rectangleElement)
                {
                    propertiesDataGridView.Rows.Add("BorderColor", rectangleElement.BorderColor.ToString(), "");
                    propertiesDataGridView.Rows.Add("BorderWidth", rectangleElement.BorderWidth.ToString("F1"), "");
                }
                else if (element is RectangleFilledElement filledElement)
                {
                    propertiesDataGridView.Rows.Add("FillColor", filledElement.FillColor.ToString(), "");
                }
            }
            finally
            {
                _isRefreshingElementProperties = false;
            }
        }

        private void SetPropertyDropdown(int rowIndex, IEnumerable<string> options, string currentValue)
        {
            if (rowIndex < 0 || rowIndex >= propertiesDataGridView.Rows.Count)
                return;

            var comboCell = new DataGridViewComboBoxCell();
            foreach (var option in options)
            {
                comboCell.Items.Add(option);
            }

            comboCell.Value = comboCell.Items.Contains(currentValue) ? currentValue : comboCell.Items[0];
            propertiesDataGridView.Rows[rowIndex].Cells[1] = comboCell;
        }

        private void PropertiesDataGridView_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isRefreshingElementProperties)
                return;

            //             
            if (e.ColumnIndex != 1 || e.RowIndex < 0)
                return;
            
            // 
            if (!_isEditMode)
                return;
            
            //             
            if (elementSelectorComboBox == null || elementSelectorComboBox.SelectedIndex <= 0)
                return;
            
            if (_currentLayout == null || _currentLayout.Elements.Count == 0)
                return;
            
            //             
            int elementIndex = elementSelectorComboBox.SelectedIndex - 1;
            if (elementIndex >= _currentLayout.Elements.Count)
                return;
            
            var element = _currentLayout.Elements[elementIndex];
            
            //             
            var propertyName = propertiesDataGridView.Rows[e.RowIndex].Cells[0].Value?.ToString();
            var newValue = propertiesDataGridView.Rows[e.RowIndex].Cells[1].Value?.ToString();
            
            if (string.IsNullOrEmpty(propertyName))
                return;
            
            //             
            try
            {
                switch (propertyName)
                {
                    case "Name":
                        element.Name = newValue ?? "";
                        break;
                    case "X":
                        if (float.TryParse(newValue, out float x))
                            element.X = x;
                        break;
                    case "Y":
                        if (float.TryParse(newValue, out float y))
                            element.Y = y;
                        break;
                    case "Width": if (float.TryParse(newValue, out float width))
                            element.Width = width;
                        break;
                    case "Height": if (float.TryParse(newValue, out float height))
                            element.Height = height;
                        break;
                    case "DataField": element.DataField = newValue ?? "";
                        propertiesDataGridView.Rows[e.RowIndex].Cells[2].Value = ResolveDataFieldValue(element.DataField);
                        break;
                    case "Visible": if (bool.TryParse(newValue, out bool visible))
                            element.Visible = visible;
                        break;
                    case "FontFamily": if (element is SingleLineElement textElement)
                            textElement.FontFamily = newValue ?? "Arial";
                        else if (element is MultiLineElement multilineElement)
                            multilineElement.FontFamily = newValue ?? "Arial";
                        break;
                    case "FontStyle": if (element is SingleLineElement textElement3 && Enum.TryParse<FontStyle>(newValue, out FontStyle fontStyle))
                            textElement3.FontStyle = fontStyle;
                        else if (element is MultiLineElement multilineElement2 && Enum.TryParse<FontStyle>(newValue, out FontStyle multilineFontStyle))
                            multilineElement2.FontStyle = multilineFontStyle;
                        break;
                    case "FontColor": if (element is SingleLineElement textElement4)
                            textElement4.FontColor = Color.FromName(newValue ?? "Black");
                        else if (element is MultiLineElement multilineElement3)
                            multilineElement3.FontColor = Color.FromName(newValue ?? "Black");
                        break;
                    case "FontSize": if (element is MultiLineElement multilineElement4 && float.TryParse(newValue, out float fontSize))
                            multilineElement4.FontSize = Math.Max(1f, fontSize);
                        break;
                    case "LineSpacing": if (element is MultiLineElement multilineElement5 && float.TryParse(newValue, out float lineSpacing))
                            multilineElement5.LineSpacing = Math.Max(0f, lineSpacing);
                        break;
                    case "BarcodeFormat": if (element is BarcodeElement barcodeElement && Enum.TryParse<BarcodeType>(newValue, out BarcodeType barcodeFormat))
                            barcodeElement.BarcodeFormat = barcodeFormat;
                        break;
                    case "QrCodeModuleSize": if (element is QrCodeElement qrCodeElement2 && int.TryParse(newValue, out int qrCodeModuleSize))
                            qrCodeElement2.QrCodeModuleSize = qrCodeModuleSize;
                        break;
                    case "QrCodeErrorCorrectionLevel": if (element is QrCodeElement qrCodeElement4 && int.TryParse(newValue, out int qrCodeErrorCorrectionLevel))
                            qrCodeElement4.QrCodeErrorCorrectionLevel = Math.Max(0, Math.Min(3, qrCodeErrorCorrectionLevel));
                        break;
                    case "BorderColor": if (element is RectangleElement rectangleElement)
                            rectangleElement.BorderColor = Color.FromName(newValue ?? "Black");
                        break;
                    case "BorderWidth": if (element is RectangleElement rectangleElement2 && float.TryParse(newValue, out float borderWidth))
                            rectangleElement2.BorderWidth = borderWidth;
                        break;
                    case "FillColor": if (element is RectangleFilledElement filledElement)
                            filledElement.FillColor = Color.FromName(newValue ?? "Black");
                        break;
                }
                
                UpdatePreview();
                
                UpdateStatus($"属性{propertyName}已经刷新为{newValue}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改元素属性失败 {ex.Message}", "修改元素属性失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 
        private void NewLayoutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var inputDialog = new InputDialog("请输入新布局名称", "NewLayout");
            if (inputDialog.ShowDialog() == DialogResult.OK)
            {
                var layoutName = inputDialog.InputText;
                if (!string.IsNullOrEmpty(layoutName))
                {
                    _currentLayout = new LabelLayout
                    {
                        Name = layoutName,
                        Width = 100,
                        Height = 50,
                        Elements = new List<IElement>(),
                        DataFields = new Dictionary<string, string>()
                    };
                    
                    UpdatePreview();
                    UpdateLayoutControls();
                    UpdateParametersGrid();
                    
                    // 
                    EnterEditMode(layoutName);
                }
            }
        }

        private void OpenLayoutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON (*.json)|*.json|?(*.*)|*.*";
                openFileDialog.InitialDirectory = GetLayoutsDirectory();
                openFileDialog.RestoreDirectory = true;
                
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _currentLayout = LoadLayoutFromFile(openFileDialog.FileName);
                        if (_currentLayout != null)
                        {
                            UpdatePreview();
                            UpdateParametersGrid();
                            UpdateStatus($": {_currentLayout.Name}");
                                                     
                            ShowToolbar();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"打开布局文件失败，原因: {ex.Message}", "打开布局失败", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveLayoutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            try
            {
                SaveLayoutToFile(_currentLayout);
                LoadLayouts(); // 
                UpdateStatus($"保存布局{_currentLayout.Name}成功");
                             
                ExitEditMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存布局失败，原因: {ex.Message}", "保存布局失败", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON (*.json)|*.json|?(*.*)|*.*";
                saveFileDialog.FileName = $"{_currentLayout.Name}.json";
                saveFileDialog.InitialDirectory = GetLayoutsDirectory();
                saveFileDialog.RestoreDirectory = true;
                
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        SaveLayoutToFile(_currentLayout, saveFileDialog.FileName);
                        LoadLayouts(); // 
                        UpdateStatus($"布局{_currentLayout.Name}另存成功");
                                           
                        ExitEditMode();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"布局另存失败，原因: {ex.Message}", "另存布局失败", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void SaveLayoutToFile(LabelLayout layout, string? filePath = null)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                var layoutsDirectory = GetLayoutsDirectory();
                Directory.CreateDirectory(layoutsDirectory);
                filePath = Path.Combine(layoutsDirectory, $"{layout.Name}.json");
            }
            
            var root = new JObject
            {
                ["name"] = layout.Name,
                ["description"] = layout.Description,
                ["width"] = layout.Width,
                ["height"] = layout.Height,
                ["marginLeft"] = layout.MarginLeft,
                ["marginRight"] = layout.MarginRight,
                ["marginTop"] = layout.MarginTop,
                ["marginBottom"] = layout.MarginBottom,
                ["landscape"] = layout.Landscape,
                ["createdAt"] = layout.CreatedAt,
                ["updatedAt"] = layout.UpdatedAt
            };

            var dataFields = new JObject();
            foreach (var field in layout.DataFields)
            {
                dataFields[field.Key] = field.Value ?? string.Empty;
            }
            root["dataFields"] = dataFields;

            var elements = new JArray();
            foreach (var element in layout.Elements)
            {
                var item = new JObject
                {
                    ["type"] = GetElementJsonType(element),
                    ["id"] = element.Id,
                    ["name"] = element.Name,
                    ["x"] = element.X,
                    ["y"] = element.Y,
                    ["width"] = element.Width,
                    ["height"] = element.Height,
                    ["visible"] = element.Visible,
                    ["dataField"] = element.DataField
                };

                switch (element)
                {
                    case SingleLineElement single:
                        item["fontFamily"] = single.FontFamily;
                        item["fontStyle"] = single.FontStyle.ToString();
                        item["fontColor"] = single.FontColor.Name;
                        break;
                    case MultiLineElement multi:
                        item["fontFamily"] = multi.FontFamily;
                        item["fontStyle"] = multi.FontStyle.ToString();
                        item["fontSize"] = multi.FontSize;
                        item["lineSpacing"] = multi.LineSpacing;
                        item["fontColor"] = multi.FontColor.Name;
                        break;
                    case ImageElement image:
                        item["imagePath"] = image.DataField;
                        break;
                    case BarcodeElement barcode:
                        item["barcodeFormat"] = barcode.BarcodeFormat.ToString();
                        break;
                    case QrCodeElement qr:
                        item["qrCodeModuleSize"] = qr.QrCodeModuleSize;
                        item["qrCodeErrorCorrectionLevel"] = qr.QrCodeErrorCorrectionLevel;
                        break;
                    case RectangleElement rectangle:
                        item["borderColor"] = rectangle.BorderColor.Name;
                        item["borderWidth"] = rectangle.BorderWidth;
                        break;
                    case RectangleFilledElement filled:
                        item["fillColor"] = filled.FillColor.Name;
                        break;
                }

                elements.Add(item);
            }

            root["elements"] = elements;

            var json = root.ToString(Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        private static string GetElementJsonType(IElement element)
        {
            return element switch
            {
                SingleLineElement => "singleline",
                MultiLineElement => "multiline",
                ImageElement => "image",
                BarcodeElement => "barcode",
                QrCodeElement => "qrcode",
                RectangleElement => "rectangle",
                RectangleFilledElement => "rectanglefilled",
                _ => "singleline"
            };
        }

        private void EditLayoutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_currentLayout == null)
            {
                MessageBox.Show("请先选择要编辑的布局", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            EnterEditMode(_currentLayout.Name);
        }

        private void ExitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AboutToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "作者：邹超\n电话:8311",
                "关于",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ReadmeToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var readmePath = GetAppPath(ReadmeFileName);

            if (!File.Exists(readmePath))
            {
                MessageBox.Show("未找到 Readme.md 文件", "说明", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Process.Start("notepad.exe", $"\"{readmePath}\"");
        }

        private void PrintPreviewToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!EnsureCanPrint())
                return;

            _printPreviewDialog?.ShowDialog(this);
        }

        private void PrintSettingsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!EnsureCanPrint())
                return;

            _printDialog?.ShowDialog(this);
        }

        private void PageSetupToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!EnsureCanPrint())
                return;

            _pageSetupDialog?.ShowDialog(this);
        }

        private void SaveImageToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_currentLayout == null)
            {
                MessageBox.Show("请先选择布局后再保存图片", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "PNG 图片 (*.png)|*.png",
                FileName = $"{_currentLayout.Name}.png",
                AddExtension = true,
                DefaultExt = "png"
            };

            if (saveDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                const float dpiScale = 8f;
                var pixelWidth = Math.Max(1, (int)Math.Round(_currentLayout.Width * dpiScale));
                var pixelHeight = Math.Max(1, (int)Math.Round(_currentLayout.Height * dpiScale));

                using var bitmap = new Bitmap(pixelWidth, pixelHeight);
                using var graphics = Graphics.FromImage(bitmap);
                graphics.Clear(Color.White);

                var drawRect = new RectangleF(0, 0, pixelWidth, pixelHeight);
                _currentLayout.RefreshTransformByDrawRegion(drawRect);
                _currentLayout.Draw(graphics);

                bitmap.Save(saveDialog.FileName, ImageFormat.Png);
                UpdateStatus($"图片已保存: {saveDialog.FileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存图片失败，原因: {ex.Message}", "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintToolStripMenuItem1_Click(object? sender, EventArgs e)
        {
            if (!EnsureCanPrint())
                return;

            try
            {
                _printDocument?.Print();
                UpdateStatus("打印任务已发送");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败，原因: {ex.Message}", "打印失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EnsureCanPrint()
        {
            if (_currentLayout == null)
            {
                MessageBox.Show("请先选择布局后再打印", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (_printDocument == null)
            {
                InitializePrinting();
            }

            ApplyLayoutPageSettings();
            return true;
        }

        private void ApplyLayoutPageSettings()
        {
            if (_currentLayout == null || _printDocument == null)
                return;

            var paperWidth = Math.Max(100, (int)Math.Round(_currentLayout.Width * 3.937f));
            var paperHeight = Math.Max(100, (int)Math.Round(_currentLayout.Height * 3.937f));

            _printDocument.DefaultPageSettings.Landscape = _currentLayout.Landscape;
            _printDocument.DefaultPageSettings.PaperSize = new PaperSize("Label", paperWidth, paperHeight);
            _printDocument.OriginAtMargins = false;
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (_currentLayout == null)
            {
                e.HasMorePages = false;
                return;
            }

            var drawRect = e.MarginBounds;
            if (drawRect.Width <= 0 || drawRect.Height <= 0)
            {
                drawRect = e.PageBounds;
            }

            var rectF = new RectangleF(drawRect.X, drawRect.Y, drawRect.Width, drawRect.Height);
            _currentLayout.RefreshTransformByDrawRegion(rectF);
            _currentLayout.Draw(e.Graphics);
            e.HasMorePages = false;
        }

        private void AddTextElementToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var element = new SingleLineElement
            {
                Name = "文本",
                X = 10,
                Y = 10,
                Width = 50,
                Height = 10,
                DataField = "{ProductName}",
                FontFamily = "Arial",
                FontColor = Color.Black
            };
            
            AddElement(element);
        }

        private void AddBarcodeElementToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("当前不处于编辑模式，无法添加条形码元素", "无法添加", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var element = new BarcodeElement
            {
                Name = "条形码",
                X = 10,
                Y = 10,
                Width = 50,
                Height = 20,
                DataField = "{Barcode}",
                BarcodeFormat = BarcodeType.Code128
            };
            
            AddElement(element);
        }

        private void AddQrCodeElementToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var element = new QrCodeElement
            {
                Name = "二维码",
                X = 10,
                Y = 10,
                Width = 30,
                Height = 30,
                DataField = "https://example.com",
                QrCodeModuleSize = 4,
                QrCodeErrorCorrectionLevel = 0
            };
            
            AddElement(element);
        }

        private void AddRectangleButton_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            var element = new RectangleElement
            {
                Name = "矩形",
                X = 10,
                Y = 10,
                Width = 50,
                Height = 30,
                BorderColor = Color.Black,
                BorderWidth = 1
            };
            
            AddElement(element);
        }

        private void AddLineButton_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            // RectangleFilledElement
            var element = new RectangleFilledElement
            {
                Name = "直线",
                X = 10,
                Y = 10,
                Width = 50,
                Height = 1,
                FillColor = Color.Black
            };
            
            AddElement(element);
        }

        private void AddElement(IElement element)
        {
            if (_currentLayout == null)
                return;
            
            if (element is BaseElement baseElement)
            {
                baseElement.LabelLayout = _currentLayout;
            }
            
            _currentLayout.Elements.Add(element);
            _currentLayout.UpdatedAt = DateTime.Now;
            
            UpdatePreview();
            UpdateElementSelector();
            UpdateStatus($"添加元素{element.Name}成功");
        }

        private void DeleteElementToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (_currentLayout == null || _currentLayout.Elements == null || _currentLayout.Elements.Count == 0)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (elementSelectorComboBox == null || elementSelectorComboBox.SelectedIndex <= 0)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int index = elementSelectorComboBox.SelectedIndex - 1;
            if (index >= 0 && index < _currentLayout.Elements.Count)
            {
                var element = _currentLayout.Elements[index];
                _currentLayout.Elements.RemoveAt(index);
                _currentLayout.UpdatedAt = DateTime.Now;
                
                UpdatePreview();
                UpdateElementSelector();
                UpdateStatus($"删除元素{element.Name}成功");
            }
        }
     
        private void AddTextButton_Click(object? sender, EventArgs e)
        {
            AddTextElementToolStripMenuItem_Click(sender, e);
        }

        private void AddBarcodeButton_Click(object? sender, EventArgs e)
        {
            AddBarcodeElementToolStripMenuItem_Click(sender, e);
        }

        private void AddMutilineButton_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var element = new MultiLineElement
            {
                Name = "多行文本",
                X = 10,
                Y = 10,
                Width = 50,
                Height = 20,
                DataField = "{Description}",
                FontFamily = "Arial",
                FontColor = Color.Black,
                FontSize = 12,
                LineSpacing = 5
            };

            AddElement(element);
        }

        private void AddImageButton_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_currentLayout == null)
            {
                MessageBox.Show("Please enter edit mode first", "Tip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var element = new ImageElement
            {
                Name = "图片",
                X = 10,
                Y = 10,
                Width = 30,
                Height = 30,
                DataField = string.Empty
            };

            AddElement(element);
        }

        private void AddQrCodeButton_Click(object? sender, EventArgs e)
        {
            AddQrCodeElementToolStripMenuItem_Click(sender, e);
        }

        private void DeleteElementButton_Click(object? sender, EventArgs e)
        {
            DeleteElementToolStripMenuItem_Click(sender, e);
        }
        private void LayoutFileComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (layoutFileComboBox == null || layoutFileComboBox.SelectedIndex < 0)
                return;

            var selectedItem = layoutFileComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedItem) || selectedItem == "(无)")
                return;

            try
            {
                var layoutPath = Path.Combine(GetLayoutsDirectory(), $"{selectedItem}.json");
                if (File.Exists(layoutPath))
                {
                    _currentLayout = LoadLayoutFromFile(layoutPath);
                    if (_currentLayout != null)
                    {
                        UpdatePreview();
                        UpdateLayoutControls();
                        UpdateElementSelector();
                        UpdateParametersGrid();
                        UpdateStatus($"布局切换为{selectedItem}");
                                           
                        //ShowToolbar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"布局切换失败，原因: {ex.Message}", "布局切换失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ElementSelectorComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isSyncingElementSelection)
                return;

            if (elementSelectorComboBox == null || elementSelectorComboBox.SelectedIndex < 0)
                return;

            if (_currentLayout == null)
                return;

            if (elementSelectorComboBox.SelectedIndex == 0)
            {
                _selectedElement = null;
                labelLayoutControl.SetSelectedElement(null);
                propertiesDataGridView.Rows.Clear();
                return;
            }

            int index = elementSelectorComboBox.SelectedIndex - 1;
            if (index >= 0 && index < _currentLayout.Elements.Count)
            {
                var element = _currentLayout.Elements[index];
                _selectedElement = element;
                labelLayoutControl.SetSelectedElement(element);
                UpdateElementProperties(element);
            }
        }

        private void WidthNumeric_ValueChanged(object? sender, EventArgs e)
        {
            if (!_isEditMode)
                return;
                
            if (_currentLayout == null || widthNumeric == null)
                return;

            _currentLayout.Width = (float)widthNumeric.Value;
            
            UpdatePreview();
            UpdateStatus($"修改标签布局宽度为{_currentLayout.Width:F1}mm");
        }

        private void HeightNumeric_ValueChanged(object? sender, EventArgs e)
        {
            if (!_isEditMode)
                return;
                
            if (_currentLayout == null || heightNumeric == null)
                return;

            _currentLayout.Height = (float)heightNumeric.Value;
            
            UpdatePreview();
            UpdateStatus($"修改标签布局高度为 {_currentLayout.Height:F1}mm");
        }

        private void ScaleLayoutButton_Click(object? sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                MessageBox.Show("请先进入编辑模式", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_currentLayout == null)
            {
                MessageBox.Show("当前没有可调整的布局", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var inputDialog = new InputDialog("请输入调整倍数（例如 1.2）", "1.0");
            if (inputDialog.ShowDialog() != DialogResult.OK)
                return;

            var rawText = inputDialog.InputText?.Trim();
            if (string.IsNullOrWhiteSpace(rawText))
                return;

            if (!float.TryParse(rawText, NumberStyles.Float, CultureInfo.CurrentCulture, out var factor) &&
                !float.TryParse(rawText, NumberStyles.Float, CultureInfo.InvariantCulture, out factor))
            {
                MessageBox.Show("调整倍数格式不正确", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (factor <= 0)
            {
                MessageBox.Show("调整倍数必须大于 0", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var originalWidth = _currentLayout.Width;
            var originalHeight = _currentLayout.Height;

            _currentLayout.MarginLeft *= factor;
            _currentLayout.MarginRight *= factor;
            _currentLayout.MarginTop *= factor;
            _currentLayout.MarginBottom *= factor;

            foreach (var element in _currentLayout.Elements)
            {
                element.X *= factor;
                element.Y *= factor;
                element.Width *= factor;
                element.Height *= factor;

                if (element is RectangleElement rectangleElement)
                {
                    rectangleElement.BorderWidth = Math.Max(0.1f, rectangleElement.BorderWidth * factor);
                }

                if (element is MultiLineElement mutilineElement)
                {
                    mutilineElement.FontSize = Math.Max(1f, mutilineElement.FontSize * factor);
                    mutilineElement.LineSpacing = Math.Max(0f, mutilineElement.LineSpacing * factor);
                }

                if (element is BarcodeElement barcodeElement)
                {
                }

                if (element is QrCodeElement qrCodeElement)
                {
                    qrCodeElement.QrCodeModuleSize = Math.Max(1, (int)Math.Round(qrCodeElement.QrCodeModuleSize * factor));
                }
            }

            // 按需求保持标签总宽度和总高度不变
            _currentLayout.Width = originalWidth;
            _currentLayout.Height = originalHeight;
            _currentLayout.UpdatedAt = DateTime.Now;

            if (_selectedElement != null)
            {
                UpdateElementProperties(_selectedElement);
            }

            UpdatePreview();
            UpdateStatus($"已按 {factor:F2} 倍完成等比例调整（标签总宽高保持不变）");
        }

        private void DeleteSelectedLayoutButton_Click(object? sender, EventArgs e)
        {
            var selected = layoutFileComboBox.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selected) || selected == "(无)")
            {
                MessageBox.Show("请先选择要删除的布局", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"确认删除布局“{selected}”？此操作不可恢复。",
                "删除确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                var layoutPath = Path.Combine(GetLayoutsDirectory(), $"{selected}.json");
                if (File.Exists(layoutPath))
                {
                    File.Delete(layoutPath);
                }

                if (_currentLayout != null && string.Equals(_currentLayout.Name, selected, StringComparison.OrdinalIgnoreCase))
                {
                    _currentLayout = null;
                    _selectedElement = null;
                    labelLayoutControl.labelLayout = null;
                    labelLayoutControl.SetSelectedElement(null);
                    labelLayoutControl.Invalidate();
                    propertiesDataGridView.Rows.Clear();
                    parametersDataGridView.Rows.Clear();
                    elementSelectorComboBox.Items.Clear();
                    elementSelectorComboBox.Items.Add("(无)");
                    elementSelectorComboBox.SelectedIndex = 0;
                }

                LoadLayouts();
                UpdateLayoutFileComboBox();
                UpdateStatus($"布局“{selected}”已删除");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除布局失败，原因: {ex.Message}", "删除失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OrientationComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isEditMode)
                return;
                
            if (_currentLayout == null)
                return;
            
            UpdatePreview();
            UpdateStatus($"当前选择的元素切换为 {(_currentLayout.Landscape ? "" : "")}");
        }
        // 
        private void EnterEditMode(string layoutName)
        {
            _isEditMode = true;
            _currentLayoutName = layoutName;
                    
            UpdateStatus($"开始编辑布局{layoutName}");
            
            UpdateLayoutControlsState();
        }
        private void ExitEditMode()
        {
            _isEditMode = false;
            _currentLayoutName = null;
            _selectedElement = null;

            if (elementSelectorComboBox != null && elementSelectorComboBox.Items.Count > 0)
            {
                _isSyncingElementSelection = true;
                elementSelectorComboBox.SelectedIndex = 0;
                _isSyncingElementSelection = false;
            }

            labelLayoutControl.SetSelectedElement(null);
            propertiesDataGridView.Rows.Clear();
          
            UpdateStatus("退出编辑模式");

            UpdateLayoutControlsState();
        }

        private void ShowToolbar()
        {
            toolStrip.Visible = true;
        }

        private void HideToolbar()
        {
            toolStrip.Visible = false;
        }

        private void UpdateLayoutControls()
        {
            if (_currentLayout == null)
                return;
         
            if (widthNumeric != null)
            {
                widthNumeric.Value = (decimal)_currentLayout.Width;
                widthNumeric.Enabled = _isEditMode;
            }
            
            if (heightNumeric != null)
            {
                heightNumeric.Value = (decimal)_currentLayout.Height;
                heightNumeric.Enabled = _isEditMode;
            }
        }

        private void UpdateLayoutControlsState()
        {
            widthNumeric.Enabled = _isEditMode;
            heightNumeric.Enabled = _isEditMode;

            if (toolStrip != null)
            {
                toolStrip.Visible = true;
                toolStrip.Enabled = _isEditMode;
            }

            if (labelLayoutControl != null)
            {
                labelLayoutControl.AllowSelection = _isEditMode;
            }

            if (elementSelectorComboBox != null)
            {
                elementSelectorComboBox.Enabled = _isEditMode;
            }

            if (propertiesDataGridView != null)
            {
                propertiesDataGridView.Enabled = _isEditMode;
            }

            if (parametersDataGridView != null)
            {
                parametersDataGridView.Enabled = true;
                parametersDataGridView.ReadOnly = false;

                if (parametersDataGridView.Columns.Count > 0)
                {
                    // 变量名列始终只读
                    parametersDataGridView.Columns[0].ReadOnly = true;
                }

                if (parametersDataGridView.Columns.Count > 1)
                {
                    // 变量值列在非编辑模式也允许修改
                    parametersDataGridView.Columns[1].ReadOnly = false;
                }
            }
        }

        private void UpdateElementSelector()
        {
            if (elementSelectorComboBox == null || _currentLayout == null)
                return;

            elementSelectorComboBox.Items.Clear();
            elementSelectorComboBox.Items.Add("(无)");
            
            foreach (var element in _currentLayout.Elements)
            {
                elementSelectorComboBox.Items.Add($"{element.Name} ({element.GetType().Name})");
            }

            _isSyncingElementSelection = true;
            elementSelectorComboBox.SelectedIndex = 0;
            _isSyncingElementSelection = false;

            _selectedElement = null;
            labelLayoutControl.SetSelectedElement(null);
        }

        private void UpdateParametersGrid()
        {
            if (parametersDataGridView == null)
                return;

            parametersDataGridView.Rows.Clear();

            if (_currentLayout == null)
                return;

            foreach (var field in _currentLayout.DataFields)
            {
                parametersDataGridView.Rows.Add(field.Key, field.Value ?? string.Empty);
            }
        }

        private void ParametersDataGridView_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_currentLayout == null || parametersDataGridView == null)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex != 1)
                return;

            var row = parametersDataGridView.Rows[e.RowIndex];
            var key = row.Cells[0].Value?.ToString();
            if (string.IsNullOrWhiteSpace(key))
                return;

            var value = row.Cells[1].Value?.ToString() ?? string.Empty;
            _currentLayout.DataFields[key] = value;
            _currentLayout.UpdatedAt = DateTime.Now;

            if (elementSelectorComboBox != null && elementSelectorComboBox.SelectedIndex > 0 &&
                _currentLayout.Elements != null && (elementSelectorComboBox.SelectedIndex - 1) < _currentLayout.Elements.Count)
            {
                var selectedElement = _currentLayout.Elements[elementSelectorComboBox.SelectedIndex - 1];
                UpdateElementProperties(selectedElement);
            }

            UpdatePreview();
            UpdateStatus($"变量 {key} 已更新");
        }

        private void LabelLayoutControl_SelectedElementChanged(object? sender, EventArgs e)
        {
            if (!_isEditMode)
                return;

            if (_isSyncingElementSelection || _currentLayout == null || elementSelectorComboBox == null)
                return;

            _isSyncingElementSelection = true;
            try
            {
                var selected = labelLayoutControl.SelectedElement;
                _selectedElement = selected;

                if (selected == null)
                {
                    elementSelectorComboBox.SelectedIndex = 0;
                    propertiesDataGridView.Rows.Clear();
                    return;
                }

                var index = _currentLayout.Elements.IndexOf(selected);
                if (index >= 0)
                {
                    elementSelectorComboBox.SelectedIndex = index + 1;
                    UpdateElementProperties(selected);
                }
            }
            finally
            {
                _isSyncingElementSelection = false;
            }
        }

        private void LabelLayoutControl_SelectedElementGeometryChanged(object? sender, EventArgs e)
        {
            if (!_isEditMode)
                return;

            var selected = labelLayoutControl.SelectedElement;
            if (selected == null)
                return;

            _selectedElement = selected;
            UpdateElementProperties(selected);
            UpdateStatus($"元素位置/尺寸已更新: X={selected.X:F2}, Y={selected.Y:F2}, W={selected.Width:F2}, H={selected.Height:F2}");
        }

        private void PropertiesDataGridView_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (propertiesDataGridView.IsCurrentCellDirty)
            {
                propertiesDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }

        private string ResolveDataFieldValue(string? raw)
        {
            var text = raw ?? string.Empty;
            if (_currentLayout == null || _currentLayout.DataFields.Count == 0 || string.IsNullOrEmpty(text))
                return text;

            if (!text.Contains('{') || !text.Contains('}'))
            {
                return text;
            }

            return System.Text.RegularExpressions.Regex.Replace(text, "\\{(?<key>[^{}]+)\\}", match =>
            {
                var key = match.Groups["key"].Value.Trim();
                return _currentLayout.DataFields.TryGetValue(key, out var value)
                    ? value ?? string.Empty
                    : match.Value;
            });
        }
    }
}








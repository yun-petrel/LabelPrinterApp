using LabelPrinterApp.Services;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;

namespace LabelPrinterApp.Models
{
    public enum BarcodeType
    {
        Code128,
        Code39,
        EAN13,
        EAN8,
        UPC_A,
        UPC_E,
        ITF,
        Codabar,
        PDF417,
        DataMatrix
    }
    public interface IElement
    {
        LabelLayout? LabelLayout { get; set; }
        string Id { get; set; }
        string Name { get; set; }
        // 位置和大小
        float X { get; set; }
        float Y { get; set; }
        float Width { get; set; }
        float Height { get; set; }
        string DataField { get; set; }
        bool IsSelected { get; set; }
        // 是否可见
        bool Visible { get; set; }
        void Draw(Graphics graphics);
    }
    public abstract class BaseElement : IElement
    {
        public LabelLayout? LabelLayout { get; set; }
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;       
        // 位置和大小
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float Rotation { get; set; }
        // 是否可见
        public bool Visible { get; set; } = true;
        // 文本内容或数据
        public string DataField { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
        public abstract void Draw(Graphics graphics);

        protected void DrawSelectionBorder(Graphics graphics, RectangleF drawRect)
        {
            if (!IsSelected)
                return;

            using var pen = new Pen(Color.Red, 1f) { DashStyle = DashStyle.Dash };
            graphics.DrawRectangle(pen, drawRect.X, drawRect.Y, drawRect.Width, drawRect.Height);
        }

        protected string TransformText()
        {
            var rawText = DataField ?? string.Empty;
            if (string.IsNullOrEmpty(rawText) || LabelLayout == null || LabelLayout.DataFields.Count == 0)
            {
                return rawText;
            }

            var fieldMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var field in LabelLayout.DataFields)
            {
                if (string.IsNullOrWhiteSpace(field.Key))
                {
                    continue;
                }

                fieldMap[field.Key] = field.Value ?? string.Empty;
            }

            if (!rawText.Contains('{') || !rawText.Contains('}'))
            {
                return rawText;
            }

            return Regex.Replace(rawText, "\\{(?<key>[^{}]+)\\}", match =>
            {
                var key = match.Groups["key"].Value.Trim();
                return fieldMap.TryGetValue(key, out var value) ? value : match.Value;
            });
        }
    }
    public class SingleLineElement : BaseElement
    {        
        // 字体设置
        public string FontFamily { get; set; } = "Arial";
        public FontStyle FontStyle { get; set; } = FontStyle.Regular;
        public Color FontColor { get; set; } = Color.Black;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;

            var text = TransformText();
            if (string.IsNullOrWhiteSpace(text)) return;

            var rect = new RectangleF(X, Y, Width, Height);
            var drawRect = LabelLayout.Transformation.TransformToDrawRect(rect);
            if (drawRect.Width <= 0 || drawRect.Height <= 0) return;

            var drawFontSize = CalculateMaxFontSize(graphics, text, drawRect);
            using var font = new Font(FontFamily, drawFontSize, FontStyle);
            using var brush = new SolidBrush(FontColor);

            using var format = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            graphics.DrawString(text, font, brush, drawRect, format);
            DrawSelectionBorder(graphics, drawRect);
        }

        private float CalculateMaxFontSize(Graphics graphics, string text, RectangleF bounds)
        {
            var low = 1f;
            var high = Math.Max(1f, Math.Min(bounds.Width, bounds.Height));

            for (var i = 0; i < 12; i++)
            {
                var mid = (low + high) / 2f;
                using var font = new Font(FontFamily, mid, FontStyle);
                var measured = graphics.MeasureString(text, font);

                if (measured.Width <= bounds.Width && measured.Height <= bounds.Height)
                {
                    low = mid;
                }
                else
                {
                    high = mid;
                }
            }

            return Math.Max(1f, low);
        }
    }
    public class MultiLineElement : BaseElement
    {
        // 字体设置
        public string FontFamily { get; set; } = "Arial";
        public FontStyle FontStyle { get; set; } = FontStyle.Regular;
        public float FontSize { get; set; } = 12;
        public Color FontColor { get; set; } = Color.Black;
        public float LineSpacing { get; set; } = 5;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            var text = TransformText();
            if (string.IsNullOrWhiteSpace(text)) return;
            var lineSpace = LabelLayout.Transformation.TransformToDrawSize(LineSpacing);
            var fontSize = Math.Max(1f, LabelLayout.Transformation.TransformToDrawSize(FontSize));
            var rect = new RectangleF(X, Y, Width, Height);
            var drawRect = LabelLayout.Transformation.TransformToDrawRect(rect);
            if (drawRect.Width <= 0 || drawRect.Height <= 0) return;

            using var drawfont = new Font(FontFamily, fontSize, FontStyle);
            using var drawbrush = new SolidBrush(FontColor);

            var lineHeight = drawfont.GetHeight(graphics) + Math.Max(0, lineSpace);
            var y = drawRect.Top;
            var maxY = drawRect.Bottom;

            var paragraphs = text.Replace("\r\n", "\n").Split('\n');
            foreach (var paragraph in paragraphs)
            {
                var lines = WrapToLines(graphics, paragraph, drawfont, drawRect.Width);
                foreach (var line in lines)
                {
                    if (y + lineHeight > maxY)
                    {
                        DrawSelectionBorder(graphics, drawRect);
                        return;
                    }

                    graphics.DrawString(line, drawfont, drawbrush, new PointF(drawRect.Left, y));
                    y += lineHeight;
                }
            }

            DrawSelectionBorder(graphics, drawRect);
        }
        private static List<string> WrapToLines(Graphics graphics, string text, Font font, float maxWidth)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text))
            {
                result.Add(string.Empty);
                return result;
            }

            var current = string.Empty;
            foreach (var ch in text)
            {
                var candidate = current + ch;
                var size = graphics.MeasureString(candidate, font);
                if (size.Width <= maxWidth || string.IsNullOrEmpty(current))
                {
                    current = candidate;
                }
                else
                {
                    result.Add(current);
                    current = ch.ToString();
                }
            }

            if (!string.IsNullOrEmpty(current))
            {
                result.Add(current);
            }

            return result;
        }
    }
    public class ImageElement : BaseElement
    {
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            var rect=new RectangleF(X, Y, Width, Height);
            var drawRect= LabelLayout.Transformation.TransformToDrawRect(rect);
            try
            {
                if (!string.IsNullOrWhiteSpace(DataField) || File.Exists(DataField))
                {
                    var img = Image.FromFile(DataField);
                    if (img != null)
                    {
                        graphics.DrawImage(img, drawRect);
                        DrawSelectionBorder(graphics, drawRect);
                        return;
                    }
                }                 
            }catch 
            {

            }
            graphics.FillRectangle(Brushes.LightGray, drawRect);
            DrawSelectionBorder(graphics, drawRect);
        }
    }
    public class BarcodeElement : BaseElement
    {
        // 条形码特定设置
        public BarcodeType BarcodeFormat { get; set; } = BarcodeType.Code128;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            var content = TransformText();
            if (string.IsNullOrWhiteSpace(content)) return;

            var rect = new RectangleF(X, Y, Width, Height);
            var drawRect = LabelLayout.Transformation.TransformToDrawRect(rect);

            var barcodeService = new BarcodeService();
            using var bitmap = barcodeService.GenerateBarcode(
                content,
                BarcodeFormat,
                Math.Max(1, (int)Math.Round(drawRect.Width)),
                Math.Max(1, (int)Math.Round(drawRect.Height)),
                0);

            graphics.DrawImage(bitmap, drawRect);
            DrawSelectionBorder(graphics, drawRect);
        }
    }
    public class QrCodeElement : BaseElement
    {
        public int QrCodeModuleSize { get; set; } = 4;
        public int QrCodeErrorCorrectionLevel { get; set; } = 0;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            var content = TransformText();
            if (string.IsNullOrWhiteSpace(content)) return;

            var rect = new RectangleF(X, Y, Width, Height);
            var drawRect = LabelLayout.Transformation.TransformToDrawRect(rect);

            var barcodeService = new BarcodeService();
            using var bitmap = barcodeService.GenerateQrCode(
                content,
                Math.Max(1, (int)Math.Round(drawRect.Width)),
                Math.Max(1, (int)Math.Round(drawRect.Height)),
                0,
                QrCodeErrorCorrectionLevel,
                QrCodeModuleSize);

            graphics.DrawImage(bitmap, drawRect);
            DrawSelectionBorder(graphics, drawRect);
        }
    }
    public class RectangleFilledElement : BaseElement
    {
        public Color FillColor { get; set; } = Color.Black;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            using var brush = new SolidBrush(FillColor);
            var rect= new RectangleF(X, Y, Width, Height);
            var drawRect= LabelLayout.Transformation.TransformToDrawRect(rect);
            graphics.FillRectangle(brush, drawRect);
            DrawSelectionBorder(graphics, drawRect);
        }
    }
    public class RectangleElement : BaseElement
    {
        public Color BorderColor { get; set; } = Color.Black;
        public float BorderWidth { get; set; } = 1;
        public override void Draw(Graphics graphics)
        {
            if (!Visible) return;
            if (LabelLayout == null) return;
            using var pen= new Pen(BorderColor, BorderWidth);
            var rect = new RectangleF(X, Y, Width, Height);
            var drawRect = LabelLayout.Transformation.TransformToDrawRect(rect);
            graphics.DrawRectangle(pen, drawRect.X, drawRect.Y, drawRect.Width, drawRect.Height);
            DrawSelectionBorder(graphics, drawRect);
        }
    }
}
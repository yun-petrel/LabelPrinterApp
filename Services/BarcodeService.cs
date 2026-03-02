using System.Drawing;
using System.Drawing.Imaging;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.Rendering;
using LabelPrinterApp.Models;

namespace LabelPrinterApp.Services
{
    public class BarcodeService
    {
        private readonly Dictionary<BarcodeType, BarcodeFormat> _formatMapping = new()
        {
            { BarcodeType.Code128, BarcodeFormat.CODE_128 },
            { BarcodeType.Code39, BarcodeFormat.CODE_39 },
            { BarcodeType.EAN13, BarcodeFormat.EAN_13 },
            { BarcodeType.EAN8, BarcodeFormat.EAN_8 },
            { BarcodeType.UPC_A, BarcodeFormat.UPC_A },
            { BarcodeType.UPC_E, BarcodeFormat.UPC_E },
            { BarcodeType.ITF, BarcodeFormat.ITF },
            { BarcodeType.Codabar, BarcodeFormat.CODABAR },
            { BarcodeType.PDF417, BarcodeFormat.PDF_417 },
            { BarcodeType.DataMatrix, BarcodeFormat.DATA_MATRIX }
        };

        /// <summary>
        /// 生成条形码图像
        /// </summary>
        public Bitmap GenerateBarcode(string content, BarcodeType barcodeType, int width, int height, int margin = 10, bool showText = true)
        {
            try
            {
                if (string.IsNullOrEmpty(content))
                    throw new ArgumentException("条形码内容不能为空");

                if (!_formatMapping.TryGetValue(barcodeType, out var zxingFormat))
                    throw new ArgumentException($"不支持的条形码格式: {barcodeType}");

                var writer = new BarcodeWriterPixelData
                {
                    Format = zxingFormat,
                    Options = new EncodingOptions
                    {
                        Width = width,
                        Height = height,
                        Margin = margin,
                        PureBarcode = !showText
                    }
                };

                var pixelData = writer.Write(content);
                
                // 将像素数据转换为Bitmap
                var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb);
                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), 
                    ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
                
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                return bitmap;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"生成条形码失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 生成二维码图像
        /// </summary>
        public Bitmap GenerateQrCode(string content, int width, int height, int margin = 2, int errorCorrectionLevel = 0, int moduleSize = 1)
        {
            try
            {
                if (string.IsNullOrEmpty(content))
                    throw new ArgumentException("二维码内容不能为空");

                var safeModuleSize = Math.Max(1, moduleSize);
                var sourceWidth = Math.Max(1, width / safeModuleSize);
                var sourceHeight = Math.Max(1, height / safeModuleSize);

                var writer = new BarcodeWriterPixelData
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new QrCodeEncodingOptions
                    {
                        Width = sourceWidth,
                        Height = sourceHeight,
                        Margin = margin,
                        ErrorCorrection = ConvertErrorCorrectionLevel(errorCorrectionLevel)
                    }
                };

                var pixelData = writer.Write(content);
                
                // 将像素数据转换为Bitmap
                var bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb);
                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), 
                    ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
                
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                if (safeModuleSize <= 1)
                    return bitmap;

                var scaled = new Bitmap(width, height, PixelFormat.Format32bppRgb);
                using (var g = Graphics.FromImage(scaled))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    g.Clear(Color.White);
                    g.DrawImage(bitmap, new Rectangle(0, 0, width, height));
                }

                bitmap.Dispose();
                return scaled;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"生成二维码失败: {ex.Message}", ex);
            }
        }

        private static ZXing.QrCode.Internal.ErrorCorrectionLevel ConvertErrorCorrectionLevel(int level)
        {
            return level switch
            {
                <= 0 => ZXing.QrCode.Internal.ErrorCorrectionLevel.L,
                1 => ZXing.QrCode.Internal.ErrorCorrectionLevel.M,
                2 => ZXing.QrCode.Internal.ErrorCorrectionLevel.Q,
                _ => ZXing.QrCode.Internal.ErrorCorrectionLevel.H
            };
        }

        /// <summary>
        /// 验证条形码内容是否有效
        /// </summary>
        public bool ValidateBarcodeContent(string content, BarcodeType barcodeType)
        {
            if (string.IsNullOrEmpty(content))
                return false;

            try
            {
                // 根据条形码类型进行基本验证
                switch (barcodeType)
                {
                    case BarcodeType.Code128:
                        // Code128 支持所有ASCII字符
                        return content.All(c => c >= 32 && c <= 126);
                        
                    case BarcodeType.Code39:
                        // Code39 支持: 0-9, A-Z, 空格, -, ., $, /, +, %
                        var code39Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ -.$/+%";
                        return content.All(c => code39Chars.Contains(c));
                        
                    case BarcodeType.EAN13:
                        // EAN13 必须是12或13位数字
                        if (content.Length != 12 && content.Length != 13)
                            return false;
                        return content.All(char.IsDigit);
                        
                    case BarcodeType.EAN8:
                        // EAN8 必须是7或8位数字
                        if (content.Length != 7 && content.Length != 8)
                            return false;
                        return content.All(char.IsDigit);
                        
                    case BarcodeType.UPC_A:
                        // UPC-A 必须是11或12位数字
                        if (content.Length != 11 && content.Length != 12)
                            return false;
                        return content.All(char.IsDigit);
                        
                    case BarcodeType.UPC_E:
                        // UPC-E 必须是6、7或8位数字
                        if (content.Length < 6 || content.Length > 8)
                            return false;
                        return content.All(char.IsDigit);
                        
                    case BarcodeType.ITF:
                        // ITF 必须是偶数位数字
                        if (content.Length % 2 != 0)
                            return false;
                        return content.All(char.IsDigit);
                        
                    case BarcodeType.Codabar:
                        // Codabar 支持: 0-9, -, $, :, /, ., +, A-D
                        var codabarChars = "0123456789-$:/.+ABCD";
                        return content.All(c => codabarChars.Contains(c.ToString().ToUpper()));
                        
                    default:
                        return true; // 其他格式不做严格验证
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 解码条形码/二维码图像
        /// </summary>
        public string DecodeBarcode(Bitmap image)
        {
            try
            {
                // 将Bitmap转换为字节数组
                var bitmapData = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), 
                    System.Drawing.Imaging.ImageLockMode.ReadOnly, image.PixelFormat);
                
                try
                {
                    var bytes = new byte[bitmapData.Stride * image.Height];
                    System.Runtime.InteropServices.Marshal.Copy(bitmapData.Scan0, bytes, 0, bytes.Length);
                    
                    var luminanceSource = new RGBLuminanceSource(bytes, image.Width, image.Height, RGBLuminanceSource.BitmapFormat.RGB32);
                    var reader = new BarcodeReaderGeneric
                    {
                        AutoRotate = true,
                        Options = new DecodingOptions
                        {
                            TryHarder = true,
                            TryInverted = true,
                            PossibleFormats = _formatMapping.Values.ToList()
                        }
                    };

                    var result = reader.Decode(luminanceSource);
                    return result?.Text ?? string.Empty;
                }
                finally
                {
                    image.UnlockBits(bitmapData);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"解码条形码失败: {ex.Message}", ex);
            }
        }
    }
}
using System.Collections.Generic;
using System.Drawing;

namespace LabelPrinterApp.Models
{
    public class LabelLayout
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        // 标签尺寸（单位：毫米）
        public float Width { get; set; } = 100; // 毫米
        public float Height { get; set; } = 50; // 毫米
        
        // 边距（毫米）
        public float MarginLeft { get; set; }
        public float MarginRight { get; set; }
        public float MarginTop { get; set; }
        public float MarginBottom { get; set; }
        
        // 打印设置
        public bool Landscape { get; set; }
        
        // 创建和更新时间
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
                
        // 标签元素列表
        public List<IElement> Elements { get; set; } = new List<IElement>();
        
        // 数据字段定义
        public Dictionary<string,string> DataFields { get; set; } = new ();
        
        public CoordinateTransformation Transformation { get;private set; }=new CoordinateTransformation();

        public void Draw(Graphics graphics)
        {
            // 绘制每个元素
            foreach (var element in Elements)
            {
                try
                {
                    //转换元素
                    element.LabelLayout = this;
                    element.Draw(graphics);
                }
                catch
                {
                }
            }
        }

        public void RefreshTransformByDrawRegion(RectangleF rect)
        {
            Transformation.Refresh(rect, Width, Height);
        }
    }
    public class CoordinateTransformation
    {
        private RectangleF _drawRect = RectangleF.Empty;
        private float _scaleX = 1f;
        private float _scaleY = 1f;

        public CoordinateTransformation() { }
        public void Refresh(RectangleF drawRect, float realWidth, float realHeight)
        {
            _drawRect = drawRect;
            _scaleX = realWidth <= 0 ? 1f : drawRect.Width / realWidth;
            _scaleY = realHeight <= 0 ? 1f : drawRect.Height / realHeight;
        }

        public float TransformToDrawSize(float realSize)
        {
            var scale = Math.Min(_scaleX, _scaleY);
            return realSize * scale;
        }

        internal PointF TransformToDrawPoint(PointF rect)
        {
            return new PointF(
                _drawRect.X + rect.X * _scaleX,
                _drawRect.Y + rect.Y * _scaleY);
        }
        internal RectangleF TransformToDrawRect(RectangleF rect)
        {
            return new RectangleF(
                _drawRect.X + rect.X * _scaleX,
                _drawRect.Y + rect.Y * _scaleY,
                rect.Width * _scaleX,
                rect.Height * _scaleY);
        }
    }
}

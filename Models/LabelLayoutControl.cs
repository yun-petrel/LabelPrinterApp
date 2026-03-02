using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelPrinterApp.Models
{
    public class LabelLayoutControl:Control
    {
        private const float BorderHitThreshold = 6f;
        private const float MoveCenterHitRadius = 12f;

        private enum DragMode
        {
            None,
            Move,
            Resize
        }

        [Flags]
        private enum ResizeEdges
        {
            None = 0,
            Left = 1,
            Right = 2,
            Top = 4,
            Bottom = 8
        }

        public LabelLayout? labelLayout;
        private Brush brush=new SolidBrush(Color.White);
        public IElement? SelectedElement { get; private set; }
        public event EventHandler? SelectedElementChanged;
        public event EventHandler? SelectedElementGeometryChanged;
        public bool AllowSelection { get; set; }

        private DragMode _dragMode;
        private Point _lastMousePoint;
        private ResizeEdges _activeResizeEdges;

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (labelLayout == null) return;
            if (!TryGetDrawRect(out var rect))
                return;
            labelLayout.RefreshTransformByDrawRegion(rect);
            e.Graphics.FillRectangle(brush,rect);
            e.Graphics.DrawRectangle(Pens.Gray, rect.X, rect.Y, rect.Width, rect.Height);
            labelLayout.Draw(e.Graphics);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            if (!AllowSelection)
                return;

            var hit = HitTestElement(e.Location);
            SetSelectedElement(hit);
            SelectedElementChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!AllowSelection || e.Button != MouseButtons.Left || SelectedElement == null)
                return;

            if (!TryGetSelectedElementDrawRect(out var drawRect, out _, out _))
                return;

            _activeResizeEdges = GetResizeEdges(e.Location, drawRect);

            if (_activeResizeEdges != ResizeEdges.None)
            {
                _dragMode = DragMode.Resize;
            }
            else if (IsPointOnCenter(e.Location, drawRect))
            {
                _dragMode = DragMode.Move;
            }

            if (_dragMode != DragMode.None)
            {
                _lastMousePoint = e.Location;
                Capture = true;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!AllowSelection)
            {
                Cursor = Cursors.Default;
                return;
            }

            if (_dragMode != DragMode.None && e.Button == MouseButtons.Left && SelectedElement != null)
            {
                if (TryGetSelectedElementDrawRect(out _, out var scaleX, out var scaleY))
                {
                    var dx = e.X - _lastMousePoint.X;
                    var dy = e.Y - _lastMousePoint.Y;

                    switch (_dragMode)
                    {
                        case DragMode.Move:
                            SelectedElement.X += dx / scaleX;
                            SelectedElement.Y += dy / scaleY;
                            break;
                        case DragMode.Resize:
                            var dxReal = dx / scaleX;
                            var dyReal = dy / scaleY;

                            if (_activeResizeEdges.HasFlag(ResizeEdges.Left))
                            {
                                SelectedElement.X += dxReal;
                                SelectedElement.Width -= dxReal;
                            }

                            if (_activeResizeEdges.HasFlag(ResizeEdges.Right))
                            {
                                SelectedElement.Width += dxReal;
                            }

                            if (_activeResizeEdges.HasFlag(ResizeEdges.Top))
                            {
                                SelectedElement.Y += dyReal;
                                SelectedElement.Height -= dyReal;
                            }

                            if (_activeResizeEdges.HasFlag(ResizeEdges.Bottom))
                            {
                                SelectedElement.Height += dyReal;
                            }

                            if (SelectedElement.Width < 1f)
                            {
                                if (_activeResizeEdges.HasFlag(ResizeEdges.Left))
                                {
                                    SelectedElement.X -= (1f - SelectedElement.Width);
                                }

                                SelectedElement.Width = 1f;
                            }

                            if (SelectedElement.Height < 1f)
                            {
                                if (_activeResizeEdges.HasFlag(ResizeEdges.Top))
                                {
                                    SelectedElement.Y -= (1f - SelectedElement.Height);
                                }

                                SelectedElement.Height = 1f;
                            }
                            break;
                    }

                    _lastMousePoint = e.Location;
                    Invalidate();
                    SelectedElementGeometryChanged?.Invoke(this, EventArgs.Empty);
                }

                return;
            }

            UpdateCursorByMousePosition(e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            _dragMode = DragMode.None;
            Capture = false;
        }

        public void SetSelectedElement(IElement? element)
        {
            if (labelLayout?.Elements == null)
            {
                SelectedElement = null;
                Invalidate();
                return;
            }

            foreach (var item in labelLayout.Elements)
            {
                item.IsSelected = ReferenceEquals(item, element);
            }

            SelectedElement = element;
            Invalidate();
        }

        private void UpdateCursorByMousePosition(Point location)
        {
            if (!TryGetSelectedElementDrawRect(out var drawRect, out _, out _))
            {
                Cursor = Cursors.Default;
                return;
            }

            if (IsPointOnBorder(location, drawRect))
            {
                var edges = GetResizeEdges(location, drawRect);
                Cursor = GetResizeCursor(edges);
            }
            else if (IsPointOnCenter(location, drawRect))
            {
                Cursor = Cursors.SizeAll;
            }
            else
            {
                Cursor = Cursors.Default;
            }
        }

        private bool IsPointOnCenter(Point point, RectangleF rect)
        {
            var centerX = rect.Left + rect.Width / 2f;
            var centerY = rect.Top + rect.Height / 2f;

            return Math.Abs(point.X - centerX) <= MoveCenterHitRadius &&
                   Math.Abs(point.Y - centerY) <= MoveCenterHitRadius;
        }

        private bool IsPointOnBorder(Point point, RectangleF rect)
        {
            return GetResizeEdges(point, rect) != ResizeEdges.None;
        }

        private ResizeEdges GetResizeEdges(Point point, RectangleF rect)
        {
            var expandedRect = rect;
            expandedRect.Inflate(BorderHitThreshold, BorderHitThreshold);

            if (!expandedRect.Contains(point))
                return ResizeEdges.None;

            var edges = ResizeEdges.None;

            if (Math.Abs(point.X - rect.Left) <= BorderHitThreshold)
                edges |= ResizeEdges.Left;

            if (Math.Abs(point.X - rect.Right) <= BorderHitThreshold)
                edges |= ResizeEdges.Right;

            if (Math.Abs(point.Y - rect.Top) <= BorderHitThreshold)
                edges |= ResizeEdges.Top;

            if (Math.Abs(point.Y - rect.Bottom) <= BorderHitThreshold)
                edges |= ResizeEdges.Bottom;

            return edges;
        }

        private static Cursor GetResizeCursor(ResizeEdges edges)
        {
            var hasLeft = edges.HasFlag(ResizeEdges.Left);
            var hasRight = edges.HasFlag(ResizeEdges.Right);
            var hasTop = edges.HasFlag(ResizeEdges.Top);
            var hasBottom = edges.HasFlag(ResizeEdges.Bottom);

            if ((hasLeft && hasTop) || (hasRight && hasBottom))
                return Cursors.SizeNWSE;

            if ((hasRight && hasTop) || (hasLeft && hasBottom))
                return Cursors.SizeNESW;

            if (hasLeft || hasRight)
                return Cursors.SizeWE;

            if (hasTop || hasBottom)
                return Cursors.SizeNS;

            return Cursors.Default;
        }

        private bool TryGetSelectedElementDrawRect(out RectangleF drawRect, out float scaleX, out float scaleY)
        {
            drawRect = RectangleF.Empty;
            scaleX = 1f;
            scaleY = 1f;

            if (labelLayout == null || SelectedElement == null)
                return false;

            if (!TryGetDrawRect(out var layoutDrawRect))
                return false;

            labelLayout.RefreshTransformByDrawRegion(layoutDrawRect);
            var elementRect = new RectangleF(SelectedElement.X, SelectedElement.Y, SelectedElement.Width, SelectedElement.Height);
            drawRect = labelLayout.Transformation.TransformToDrawRect(elementRect);

            if (labelLayout.Width <= 0 || labelLayout.Height <= 0)
                return false;

            scaleX = layoutDrawRect.Width / labelLayout.Width;
            scaleY = layoutDrawRect.Height / labelLayout.Height;

            if (scaleX <= 0 || scaleY <= 0)
                return false;

            return true;
        }

        private IElement? HitTestElement(Point location)
        {
            if (labelLayout?.Elements == null)
                return null;

            if (!TryGetDrawRect(out var rect))
                return null;

            labelLayout.RefreshTransformByDrawRegion(rect);

            for (var i = labelLayout.Elements.Count - 1; i >= 0; i--)
            {
                var element = labelLayout.Elements[i];
                var elementRect = new RectangleF(element.X, element.Y, element.Width, element.Height);
                var drawRect = labelLayout.Transformation.TransformToDrawRect(elementRect);
                if (drawRect.Contains(location))
                {
                    return element;
                }
            }

            return null;
        }

        private bool TryGetDrawRect(out RectangleF rect)
        {
            rect = RectangleF.Empty;

            if (labelLayout == null)
                return false;

            var width = labelLayout.Width;
            var height = labelLayout.Height;

            if (width <= 0 || height <= 0)
                return false;

            var kw = Width / width;
            var kh = Height / height;
            var k = Math.Min(kw, kh);

            rect = new RectangleF((Width - width * k) / 2, (Height - height * k) / 2, width * k, height * k);
            return true;
        }
    }
}

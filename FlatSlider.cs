using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GigaPrime3D
{
    /// <summary>
    /// Owner-drawn dark horizontal slider used in place of the stock WinForms
    /// TrackBar so the sidebar matches the WPF demo's dark scientific look.
    ///
    /// Integer-valued. The WPF demo uses double Slider.Value, but every handler
    /// casts to float/int, so integer steps reproduce the same behavior. Like the
    /// WPF Slider, ValueChanged fires only when Value actually changes - setting
    /// Value to its current value is a no-op (lets the _updatingUi guard work).
    ///
    /// Supports mouse drag/click, keyboard arrows/Home/End/PageUp/PageDown, and
    /// the mouse wheel.
    /// </summary>
    public class FlatSlider : Control
    {
        // ---- Theme -------------------------------------------------------------
        public static Color TrackColor = Color.FromArgb(255, 0x3C, 0x42, 0x4A); // dark track
        public static Color FillColor  = Color.FromArgb(255, 0x5A, 0xAA, 0xEB); // accent fill (left of thumb)
        public static Color ThumbColor = Color.FromArgb(255, 0xF0, 0xF2, 0xF5); // near-white thumb
        public static Color ThumbBorder = Color.FromArgb(255, 0x20, 0x24, 0x28);
        // ------------------------------------------------------------------------

        private int _min = 0;
        private int _max = 100;
        private int _value = 0;
        private bool _dragging = false;

        private const int ThumbW = 12;
        private const int TrackH = 4;

        public event EventHandler ValueChanged;

        public FlatSlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            TabStop = true;
            Height = 24;
            Width = 250;
        }

        public int Minimum
        {
            get => _min;
            set { _min = value; if (_max < _min) _max = _min; SetValueInternal(_value, false); Invalidate(); }
        }

        public int Maximum
        {
            get => _max;
            set { _max = value; if (_max < _min) _max = _min; SetValueInternal(_value, false); Invalidate(); }
        }

        public int Value
        {
            get => _value;
            set => SetValueInternal(value, true);
        }

        private void SetValueInternal(int v, bool raise)
        {
            if (v < _min) v = _min;
            if (v > _max) v = _max;
            if (v == _value) return;
            _value = v;
            Invalidate();
            if (raise) ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        private int TrackLeft  => ThumbW / 2 + 1;
        private int TrackRight => Width - ThumbW / 2 - 1;

        private int ValueToX(int v)
        {
            if (_max == _min) return TrackLeft;
            double frac = (double)(v - _min) / (_max - _min);
            return TrackLeft + (int)Math.Round(frac * (TrackRight - TrackLeft));
        }

        private int XToValue(int x)
        {
            if (TrackRight == TrackLeft) return _min;
            double frac = (double)(x - TrackLeft) / (TrackRight - TrackLeft);
            if (frac < 0) frac = 0;
            if (frac > 1) frac = 1;
            return _min + (int)Math.Round(frac * (_max - _min));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int midY = Height / 2;
            int thumbX = ValueToX(_value);

            // track
            var trackRect = new Rectangle(TrackLeft, midY - TrackH / 2, TrackRight - TrackLeft, TrackH);
            using (var b = new SolidBrush(TrackColor))
                g.FillRectangle(b, trackRect);

            // fill up to thumb
            if (thumbX > TrackLeft)
            {
                var fillRect = new Rectangle(TrackLeft, midY - TrackH / 2, thumbX - TrackLeft, TrackH);
                using (var b = new SolidBrush(FillColor))
                    g.FillRectangle(b, fillRect);
            }

            // thumb
            var thumbRect = new Rectangle(thumbX - ThumbW / 2, midY - ThumbW / 2, ThumbW, ThumbW);
            using (var b = new SolidBrush(ThumbColor))
                g.FillEllipse(b, thumbRect);
            using (var p = new Pen(ThumbBorder))
                g.DrawEllipse(p, thumbRect);

            if (Focused)
            {
                using (var p = new Pen(FillColor) { DashStyle = DashStyle.Dot })
                    g.DrawEllipse(p, Rectangle.Inflate(thumbRect, 2, 2));
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                _dragging = true;
                Value = XToValue(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging)
                Value = XToValue(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Value += e.Delta > 0 ? 1 : -1;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.Home:
                case Keys.End:
                case Keys.PageUp:
                case Keys.PageDown:
                    return true;
            }
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int page = Math.Max(1, (_max - _min) / 10);
            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.Down:     Value -= 1; break;
                case Keys.Right:
                case Keys.Up:       Value += 1; break;
                case Keys.PageDown: Value -= page; break;
                case Keys.PageUp:   Value += page; break;
                case Keys.Home:     Value = _min; break;
                case Keys.End:      Value = _max; break;
                default: return;
            }
            e.Handled = true;
        }

        protected override void OnGotFocus(EventArgs e)  { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    }
}

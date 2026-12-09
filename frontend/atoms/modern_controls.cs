#region HEADER
// File: modern_controls.cs
// Project: CV_Analyser
// Description: GDI+ vector icon renderer and modern Zinc WinForms atom controls
#endregion

#region LIBRARIES
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Atoms
{
    #region ENUMS
    /// <summary>
    /// Supported crisp vector icon glyphs rendered via GDI+ without external image assets.
    /// </summary>
    public enum VectorIconKind
    {
        Folder,
        Search,
        Sparkles,
        Matrix,
        Settings,
        EyeOpen,
        EyeClosed,
        Trash,
        Check,
        Warning,
        Export,
        Plus,
        Refresh,
        Back,
        User,
        Shield
    }
    #endregion

    #region VECTOR ICONS
    /// <summary>
    /// Renders anti-aliased GDI+ vector icons on demand at any DPI/pixel size.
    /// </summary>
    public static class C_Vector_Icons
    {
        /// <summary>
        /// Renders the requested vector icon into a transparent ARGB bitmap.
        /// Caller owns the returned Bitmap and should dispose it when replaced.
        /// </summary>
        public static Bitmap Render(VectorIconKind kind, int sizePx, Color strokeColor)
        {
            int size = Math.Max(8, sizePx);
            Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                float scale = size / 24.0f;
                float strokeWidth = Math.Max(1.35f, 1.85f * scale);

                using (Pen pen = new Pen(strokeColor, strokeWidth))
                using (SolidBrush brush = new SolidBrush(strokeColor))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    DrawGlyph(g, pen, brush, kind, scale);
                }
            }

            return bitmap;
        }

        private static PointF P(float x, float y, float s)
        {
            return new PointF(x * s, y * s);
        }

        private static RectangleF R(float x, float y, float w, float h, float s)
        {
            return new RectangleF(x * s, y * s, w * s, h * s);
        }

        private static void DrawGlyph(Graphics g, Pen pen, SolidBrush brush, VectorIconKind kind, float s)
        {
            switch (kind)
            {
                case VectorIconKind.Folder:
                {
                    PointF[] pts = new PointF[]
                    {
                        P(3f, 6f, s),
                        P(9.5f, 6f, s),
                        P(11.5f, 8.5f, s),
                        P(21f, 8.5f, s),
                        P(21f, 18.5f, s),
                        P(3f, 18.5f, s)
                    };
                    g.DrawPolygon(pen, pts);
                    break;
                }
                case VectorIconKind.Search:
                {
                    g.DrawEllipse(pen, R(4f, 4f, 11.5f, 11.5f, s));
                    g.DrawLine(pen, P(14f, 14f, s), P(20f, 20f, s));
                    break;
                }
                case VectorIconKind.Sparkles:
                {
                    PointF[] star = new PointF[]
                    {
                        P(11f, 3f, s),
                        P(12.8f, 8.2f, s),
                        P(18f, 10f, s),
                        P(12.8f, 11.8f, s),
                        P(11f, 17f, s),
                        P(9.2f, 11.8f, s),
                        P(4f, 10f, s),
                        P(9.2f, 8.2f, s)
                    };
                    g.DrawPolygon(pen, star);
                    g.DrawLine(pen, P(18.5f, 15f, s), P(18.5f, 20f, s));
                    g.DrawLine(pen, P(16f, 17.5f, s), P(21f, 17.5f, s));
                    break;
                }
                case VectorIconKind.Matrix:
                {
                    g.DrawRectangle(pen, 3.5f * s, 3.5f * s, 7f * s, 7f * s);
                    g.DrawRectangle(pen, 13.5f * s, 3.5f * s, 7f * s, 7f * s);
                    g.DrawRectangle(pen, 3.5f * s, 13.5f * s, 7f * s, 7f * s);
                    g.DrawRectangle(pen, 13.5f * s, 13.5f * s, 7f * s, 7f * s);
                    break;
                }
                case VectorIconKind.Settings:
                {
                    g.DrawEllipse(pen, R(8.5f, 8.5f, 7f, 7f, s));
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * (Math.PI / 4.0);
                        float x1 = 12f + (float)(Math.Cos(angle) * 6.2);
                        float y1 = 12f + (float)(Math.Sin(angle) * 6.2);
                        float x2 = 12f + (float)(Math.Cos(angle) * 9.2);
                        float y2 = 12f + (float)(Math.Sin(angle) * 9.2);
                        g.DrawLine(pen, P(x1, y1, s), P(x2, y2, s));
                    }
                    break;
                }
                case VectorIconKind.EyeOpen:
                {
                    g.DrawBezier(pen, P(2.5f, 12f, s), P(6.5f, 5.5f, s), P(17.5f, 5.5f, s), P(21.5f, 12f, s));
                    g.DrawBezier(pen, P(2.5f, 12f, s), P(6.5f, 18.5f, s), P(17.5f, 18.5f, s), P(21.5f, 12f, s));
                    g.DrawEllipse(pen, R(9.2f, 9.2f, 5.6f, 5.6f, s));
                    break;
                }
                case VectorIconKind.EyeClosed:
                {
                    g.DrawBezier(pen, P(2.5f, 12f, s), P(6.5f, 6.2f, s), P(17.5f, 6.2f, s), P(21.5f, 12f, s));
                    g.DrawBezier(pen, P(2.5f, 12f, s), P(6.5f, 17.8f, s), P(17.5f, 17.8f, s), P(21.5f, 12f, s));
                    g.DrawLine(pen, P(4f, 20f, s), P(20f, 4f, s));
                    break;
                }
                case VectorIconKind.Trash:
                {
                    g.DrawLine(pen, P(4f, 6.5f, s), P(20f, 6.5f, s));
                    g.DrawLine(pen, P(9f, 6.5f, s), P(9.5f, 4f, s));
                    g.DrawLine(pen, P(9.5f, 4f, s), P(14.5f, 4f, s));
                    g.DrawLine(pen, P(14.5f, 4f, s), P(15f, 6.5f, s));
                    PointF[] body = new PointF[]
                    {
                        P(6f, 6.5f, s),
                        P(18f, 6.5f, s),
                        P(17f, 20f, s),
                        P(7f, 20f, s)
                    };
                    g.DrawPolygon(pen, body);
                    g.DrawLine(pen, P(10f, 10.5f, s), P(10f, 16.5f, s));
                    g.DrawLine(pen, P(14f, 10.5f, s), P(14f, 16.5f, s));
                    break;
                }
                case VectorIconKind.Check:
                {
                    g.DrawLine(pen, P(4.5f, 12.5f, s), P(9.5f, 17.5f, s));
                    g.DrawLine(pen, P(9.5f, 17.5f, s), P(19.5f, 6.5f, s));
                    break;
                }
                case VectorIconKind.Warning:
                {
                    PointF[] tri = new PointF[]
                    {
                        P(12f, 3.5f, s),
                        P(21f, 19.5f, s),
                        P(3f, 19.5f, s)
                    };
                    g.DrawPolygon(pen, tri);
                    g.DrawLine(pen, P(12f, 9.5f, s), P(12f, 14f, s));
                    g.FillEllipse(brush, R(11f, 16.2f, 2f, 2f, s));
                    break;
                }
                case VectorIconKind.Export:
                {
                    g.DrawLine(pen, P(12f, 15f, s), P(12f, 4f, s));
                    g.DrawLine(pen, P(8f, 8f, s), P(12f, 4f, s));
                    g.DrawLine(pen, P(16f, 8f, s), P(12f, 4f, s));
                    g.DrawLine(pen, P(4.5f, 14.5f, s), P(4.5f, 19.5f, s));
                    g.DrawLine(pen, P(4.5f, 19.5f, s), P(19.5f, 19.5f, s));
                    g.DrawLine(pen, P(19.5f, 19.5f, s), P(19.5f, 14.5f, s));
                    break;
                }
                case VectorIconKind.Plus:
                {
                    g.DrawLine(pen, P(12f, 5f, s), P(12f, 19f, s));
                    g.DrawLine(pen, P(5f, 12f, s), P(19f, 12f, s));
                    break;
                }
                case VectorIconKind.Refresh:
                {
                    g.DrawArc(pen, R(4.5f, 4.5f, 15f, 15f, s), 35f, 285f);
                    g.DrawLine(pen, P(16.5f, 4.5f, s), P(19.5f, 7.5f, s));
                    g.DrawLine(pen, P(19.5f, 7.5f, s), P(15.5f, 8.8f, s));
                    break;
                }
                case VectorIconKind.Back:
                {
                    g.DrawLine(pen, P(19f, 12f, s), P(5f, 12f, s));
                    g.DrawLine(pen, P(11f, 6f, s), P(5f, 12f, s));
                    g.DrawLine(pen, P(11f, 18f, s), P(5f, 12f, s));
                    break;
                }
                case VectorIconKind.User:
                {
                    g.DrawEllipse(pen, R(8.2f, 4f, 7.6f, 7.6f, s));
                    g.DrawArc(pen, R(4.5f, 13.5f, 15f, 12f, s), 185f, 170f);
                    break;
                }
                case VectorIconKind.Shield:
                {
                    PointF[] shield = new PointF[]
                    {
                        P(12f, 3f, s),
                        P(19.5f, 6f, s),
                        P(19.5f, 12f, s),
                        P(12f, 21f, s),
                        P(4.5f, 12f, s),
                        P(4.5f, 6f, s)
                    };
                    g.DrawPolygon(pen, shield);
                    g.DrawLine(pen, P(9f, 12f, s), P(11.2f, 14.5f, s));
                    g.DrawLine(pen, P(11.2f, 14.5f, s), P(15.5f, 9.5f, s));
                    break;
                }
            }
        }
    }
    #endregion

    #region CONTROLS
    /// <summary>
    /// Rounded bordered Zinc card container with flicker-free painting.
    /// </summary>
    public class C_Modern_Card : Panel
    {
        private int _borderRadius = 10;
        private bool _showBorder = true;

        [DefaultValue(10)]
        public int BorderRadius
        {
            get { return _borderRadius; }
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(true)]
        public bool ShowBorder
        {
            get { return _showBorder; }
            set { _showBorder = value; Invalidate(); }
        }

        public C_Modern_Card()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
            DoubleBuffered = true;
            Padding = new Padding(16);
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            BackColor = C_Theme.SurfaceCard;
            ForeColor = C_Theme.TextPrimary;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Parent != null ? Parent.BackColor : C_Theme.CanvasBg;
            if (parentBg == Color.Transparent)
            {
                parentBg = C_Theme.CanvasBg;
            }
            using (SolidBrush parentBrush = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(parentBrush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));

            using (GraphicsPath path = C_Theme.CreateRoundedRectPath(rect, _borderRadius))
            using (SolidBrush fillBrush = new SolidBrush(BackColor == Color.Transparent ? C_Theme.SurfaceCard : BackColor))
            {
                e.Graphics.FillPath(fillBrush, path);
                if (_showBorder)
                {
                    using (Pen borderPen = new Pen(C_Theme.BorderLine, 1f))
                    {
                        e.Graphics.DrawPath(borderPen, path);
                    }
                }
            }

            base.OnPaint(e);
        }
    }

    /// <summary>
    /// Compact pill-shaped status badge supporting neutral, accent, success, warning, and danger tones.
    /// </summary>
    public class C_Badge_Pill : Label
    {
        private string _tone = "neutral";

        [DefaultValue("neutral")]
        public string Tone
        {
            get { return _tone; }
            set
            {
                _tone = string.IsNullOrWhiteSpace(value) ? "neutral" : value.Trim().ToLowerInvariant();
                ApplyTheme();
            }
        }

        public C_Badge_Pill()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
            AutoSize = false;
            TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
            Padding = new Padding(10, 3, 10, 3);
            Size = new Size(120, 24);
            ApplyTheme();
        }

        public void SetBadge(string text, string tone)
        {
            Text = text ?? string.Empty;
            Tone = tone;
            Size preferred = GetPreferredSize(new Size(400, 32));
            Width = Math.Max(64, preferred.Width + 16);
            Height = Math.Max(22, preferred.Height + 6);
            Invalidate();
        }

        public void ApplyTheme()
        {
            Color bg;
            Color fg;
            ResolveColors(out bg, out fg);
            BackColor = bg;
            ForeColor = fg;
            Invalidate();
        }

        private void ResolveColors(out Color bg, out Color fg)
        {
            switch (_tone)
            {
                case "success":
                    bg = C_Theme.SuccessBg;
                    fg = C_Theme.SuccessFg;
                    break;
                case "warning":
                    bg = C_Theme.WarningBg;
                    fg = C_Theme.WarningFg;
                    break;
                case "danger":
                case "error":
                    bg = C_Theme.DangerBg;
                    fg = C_Theme.DangerFg;
                    break;
                case "accent":
                case "info":
                    bg = C_Theme.AccentSoft;
                    fg = C_Theme.AccentPrimary;
                    break;
                default:
                    bg = C_Theme.SurfaceMuted;
                    fg = C_Theme.TextSecondary;
                    break;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBg = Parent != null ? Parent.BackColor : C_Theme.CanvasBg;
            if (parentBg == Color.Transparent)
            {
                parentBg = C_Theme.CanvasBg;
            }
            using (SolidBrush parentBrush = new SolidBrush(parentBg))
            {
                e.Graphics.FillRectangle(parentBrush, ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            int radius = Math.Max(4, rect.Height / 2);

            Color bg;
            Color fg;
            ResolveColors(out bg, out fg);

            using (GraphicsPath path = C_Theme.CreateRoundedRectPath(rect, radius))
            using (SolidBrush bgBrush = new SolidBrush(bg))
            using (Pen borderPen = new Pen(C_Theme.BorderLine, 1f))
            {
                e.Graphics.FillPath(bgBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text ?? string.Empty,
                Font,
                ClientRectangle,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    /// <summary>
    /// Inline notification banner with severity styling, vector icon, and optional auto-hide timer.
    /// </summary>
    public class C_Toast_Banner : Panel
    {
        private readonly PictureBox _iconBox;
        private readonly Label _messageLabel;
        private readonly Button _closeButton;
        private readonly Timer _hideTimer;
        private string _severity = "info";

        public C_Toast_Banner()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);
            DoubleBuffered = true;
            Height = 40;
            Padding = new Padding(12, 6, 8, 6);
            Visible = false;

            _iconBox = new PictureBox();
            _iconBox.Size = new Size(18, 18);
            _iconBox.SizeMode = PictureBoxSizeMode.Zoom;
            _iconBox.Dock = DockStyle.Left;
            _iconBox.Margin = new Padding(0, 0, 8, 0);
            _iconBox.BackColor = Color.Transparent;

            _closeButton = new Button();
            _closeButton.Text = "×";
            _closeButton.Width = 26;
            _closeButton.Dock = DockStyle.Right;
            _closeButton.FlatStyle = FlatStyle.Flat;
            _closeButton.FlatAppearance.BorderSize = 0;
            _closeButton.Cursor = Cursors.Hand;
            _closeButton.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            _closeButton.Click += OnCloseClick;

            _messageLabel = new Label();
            _messageLabel.Dock = DockStyle.Fill;
            _messageLabel.TextAlign = ContentAlignment.MiddleLeft;
            _messageLabel.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            _messageLabel.Padding = new Padding(8, 0, 8, 0);
            _messageLabel.BackColor = Color.Transparent;

            Controls.Add(_messageLabel);
            Controls.Add(_iconBox);
            Controls.Add(_closeButton);

            _hideTimer = new Timer();
            _hideTimer.Tick += OnHideTimerTick;

            ApplyTheme();
        }

        public void ShowToast(string message, string severity = "info", int autoHideMs = 4000)
        {
            _hideTimer.Stop();
            _severity = string.IsNullOrWhiteSpace(severity) ? "info" : severity.Trim().ToLowerInvariant();
            _messageLabel.Text = message ?? string.Empty;
            ApplyTheme();
            Visible = true;
            BringToFront();

            if (autoHideMs > 0)
            {
                _hideTimer.Interval = autoHideMs;
                _hideTimer.Start();
            }
        }

        public void ApplyTheme()
        {
            Color bg;
            Color fg;
            VectorIconKind iconKind;

            switch (_severity)
            {
                case "success":
                    bg = C_Theme.SuccessBg;
                    fg = C_Theme.SuccessFg;
                    iconKind = VectorIconKind.Check;
                    break;
                case "warning":
                    bg = C_Theme.WarningBg;
                    fg = C_Theme.WarningFg;
                    iconKind = VectorIconKind.Warning;
                    break;
                case "error":
                case "danger":
                    bg = C_Theme.DangerBg;
                    fg = C_Theme.DangerFg;
                    iconKind = VectorIconKind.Warning;
                    break;
                default:
                    bg = C_Theme.AccentSoft;
                    fg = C_Theme.AccentPrimary;
                    iconKind = VectorIconKind.Sparkles;
                    break;
            }

            BackColor = bg;
            ForeColor = fg;
            _messageLabel.ForeColor = fg;
            _closeButton.BackColor = bg;
            _closeButton.ForeColor = fg;
            _closeButton.FlatAppearance.MouseOverBackColor = C_Theme.SurfaceMuted;

            Image oldIcon = _iconBox.Image;
            _iconBox.Image = C_Vector_Icons.Render(iconKind, 18, fg);
            if (oldIcon != null)
            {
                oldIcon.Dispose();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using (GraphicsPath path = C_Theme.CreateRoundedRectPath(rect, 8))
            using (SolidBrush bgBrush = new SolidBrush(BackColor))
            using (Pen borderPen = new Pen(C_Theme.BorderLine, 1f))
            {
                e.Graphics.FillPath(bgBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }
        }

        private void OnCloseClick(object sender, EventArgs e)
        {
            _hideTimer.Stop();
            Visible = false;
        }

        private void OnHideTimerTick(object sender, EventArgs e)
        {
            _hideTimer.Stop();
            Visible = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _hideTimer.Stop();
                _hideTimer.Dispose();
                if (_iconBox.Image != null)
                {
                    _iconBox.Image.Dispose();
                    _iconBox.Image = null;
                }
            }
            base.Dispose(disposing);
        }
    }
    #endregion
}

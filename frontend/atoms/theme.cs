#region HEADER
// File: theme.cs
// Project: CV_Analyser
// Description: Zinc Light and Zinc Dark design tokens, double buffering, and WinForms styling helpers
#endregion

#region LIBRARIES
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
#endregion

namespace CV_Analyser.Frontend.Atoms
{
    #region CLASSES
    /// <summary>
    /// Centralized Zinc Light / Zinc Dark palette and WinForms control styling utilities.
    /// </summary>
    public static class C_Theme
    {
        #region FIELDS
        private static bool _isDark;
        private static readonly ConditionalWeakTable<DataGridView, object> _paintedGrids = new ConditionalWeakTable<DataGridView, object>();
        private static readonly ConditionalWeakTable<Control, object> _nativeThemeHooks = new ConditionalWeakTable<Control, object>();

        [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr window, string subAppName, string subIdList);

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

        private const int UseImmersiveDarkMode = 20;
        private const int UseImmersiveDarkModeLegacy = 19;

        // Zinc Light tokens
        private static readonly Color LightCanvasBg = ColorTranslator.FromHtml("#F9FAFB");
        private static readonly Color LightSurfaceCard = ColorTranslator.FromHtml("#FFFFFF");
        private static readonly Color LightSurfaceMuted = ColorTranslator.FromHtml("#F3F4F6");
        private static readonly Color LightBorderLine = ColorTranslator.FromHtml("#E5E7EB");
        private static readonly Color LightTextPrimary = ColorTranslator.FromHtml("#111827");
        private static readonly Color LightTextSecondary = ColorTranslator.FromHtml("#4B5563");
        private static readonly Color LightTextMuted = ColorTranslator.FromHtml("#6B7280");
        private static readonly Color LightAccentPrimary = ColorTranslator.FromHtml("#2563EB");
        private static readonly Color LightAccentHover = ColorTranslator.FromHtml("#1D4ED8");
        private static readonly Color LightAccentSoft = ColorTranslator.FromHtml("#EFF6FF");

        // Zinc Dark tokens
        private static readonly Color DarkCanvasBg = ColorTranslator.FromHtml("#09090B");
        private static readonly Color DarkSurfaceCard = ColorTranslator.FromHtml("#18181B");
        private static readonly Color DarkSurfaceMuted = ColorTranslator.FromHtml("#27272A");
        private static readonly Color DarkBorderLine = ColorTranslator.FromHtml("#27272A");
        private static readonly Color DarkTextPrimary = ColorTranslator.FromHtml("#FAFAFA");
        private static readonly Color DarkTextSecondary = ColorTranslator.FromHtml("#A1A1AA");
        private static readonly Color DarkTextMuted = ColorTranslator.FromHtml("#71717A");
        private static readonly Color DarkAccentPrimary = ColorTranslator.FromHtml("#3B82F6");
        private static readonly Color DarkAccentHover = ColorTranslator.FromHtml("#2563EB");
        private static readonly Color DarkAccentSoft = ColorTranslator.FromHtml("#1E293B");

        // Semantic status tokens
        private static readonly Color LightSuccessBg = ColorTranslator.FromHtml("#ECFDF5");
        private static readonly Color LightSuccessFg = ColorTranslator.FromHtml("#065F46");
        private static readonly Color DarkSuccessBg = ColorTranslator.FromHtml("#064E3B");
        private static readonly Color DarkSuccessFg = ColorTranslator.FromHtml("#6EE7B7");

        private static readonly Color LightWarningBg = ColorTranslator.FromHtml("#FFFBEB");
        private static readonly Color LightWarningFg = ColorTranslator.FromHtml("#92400E");
        private static readonly Color DarkWarningBg = ColorTranslator.FromHtml("#451A03");
        private static readonly Color DarkWarningFg = ColorTranslator.FromHtml("#FCD34D");

        private static readonly Color LightDangerBg = ColorTranslator.FromHtml("#FEF2F2");
        private static readonly Color LightDangerFg = ColorTranslator.FromHtml("#991B1B");
        private static readonly Color DarkDangerBg = ColorTranslator.FromHtml("#450A0A");
        private static readonly Color DarkDangerFg = ColorTranslator.FromHtml("#FCA5A5");

        private static readonly Color LightDangerSolid = ColorTranslator.FromHtml("#DC2626");
        private static readonly Color LightDangerSolidHover = ColorTranslator.FromHtml("#B91C1C");
        private static readonly Color DarkDangerSolid = ColorTranslator.FromHtml("#EF4444");
        private static readonly Color DarkDangerSolidHover = ColorTranslator.FromHtml("#DC2626");
        #endregion

        #region PROPERTIES
        public static bool IsDark { get { return _isDark; } }
        public static string CurrentThemeMode { get { return _isDark ? "Dark" : "Light"; } }

        public static Color CanvasBg { get { return _isDark ? DarkCanvasBg : LightCanvasBg; } }
        public static Color SurfaceCard { get { return _isDark ? DarkSurfaceCard : LightSurfaceCard; } }
        public static Color SurfaceMuted { get { return _isDark ? DarkSurfaceMuted : LightSurfaceMuted; } }
        public static Color BorderLine { get { return _isDark ? DarkBorderLine : LightBorderLine; } }
        public static Color TextPrimary { get { return _isDark ? DarkTextPrimary : LightTextPrimary; } }
        public static Color TextSecondary { get { return _isDark ? DarkTextSecondary : LightTextSecondary; } }
        public static Color TextMuted { get { return _isDark ? DarkTextMuted : LightTextMuted; } }
        public static Color AccentPrimary { get { return _isDark ? DarkAccentPrimary : LightAccentPrimary; } }
        public static Color AccentHover { get { return _isDark ? DarkAccentHover : LightAccentHover; } }
        public static Color AccentSoft { get { return _isDark ? DarkAccentSoft : LightAccentSoft; } }

        public static Color SuccessBg { get { return _isDark ? DarkSuccessBg : LightSuccessBg; } }
        public static Color SuccessFg { get { return _isDark ? DarkSuccessFg : LightSuccessFg; } }
        public static Color WarningBg { get { return _isDark ? DarkWarningBg : LightWarningBg; } }
        public static Color WarningFg { get { return _isDark ? DarkWarningFg : LightWarningFg; } }
        public static Color DangerBg { get { return _isDark ? DarkDangerBg : LightDangerBg; } }
        public static Color DangerFg { get { return _isDark ? DarkDangerFg : LightDangerFg; } }

        public static Color InputBg { get { return _isDark ? Color.FromArgb(18, 18, 22) : LightSurfaceCard; } }
        public static Color InputErrorBg { get { return _isDark ? DarkDangerBg : LightDangerBg; } }
        public static Color InputValidBg { get { return _isDark ? DarkSuccessBg : LightSuccessBg; } }
        #endregion

        #region PUBLIC METHODS
        /// <summary>
        /// Sets the active Zinc theme mode ("Light" or "Dark"). Defaults to Light for unknown values.
        /// </summary>
        public static void SetThemeMode(string themeMode)
        {
            if (string.IsNullOrWhiteSpace(themeMode))
            {
                _isDark = false;
                return;
            }

            if (string.Equals(themeMode.Trim(), "System", StringComparison.OrdinalIgnoreCase))
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object value = key == null ? null : key.GetValue("AppsUseLightTheme");
                    _isDark = value is int && (int)value == 0;
                }
            }
            else _isDark = string.Equals(themeMode.Trim(), "Dark", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Enables DoubleBuffered on any WinForms control via non-public Control property to eliminate flicker.
        /// </summary>
        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null)
            {
                return;
            }

            try
            {
                PropertyInfo prop = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (prop != null && prop.CanWrite)
                {
                    prop.SetValue(control, true, null);
                }
            }
            catch
            {
                // Ignore if restricted by host environment
            }
        }

        /// <summary>
        /// Applies the active Zinc Light or Dark theme recursively to a Form and its child controls.
        /// </summary>
        public static void ApplyFormTheme(Form form)
        {
            if (form == null)
            {
                return;
            }

            form.SuspendLayout();
            try
            {
                EnableDoubleBuffering(form);
                form.BackColor = CanvasBg;
                form.ForeColor = TextPrimary;

                foreach (Control child in form.Controls)
                {
                    ApplyControlThemeRecursive(child);
                }
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        /// <summary>
        /// Requests Windows dark title-bar rendering for a themed form where supported.
        /// </summary>
        public static void ApplyWindowChrome(Form form)
        {
            if (form == null || !form.IsHandleCreated || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            {
                return;
            }

            int dark = _isDark && !SystemInformation.HighContrast ? 1 : 0;
            int result = DwmSetWindowAttribute(form.Handle, UseImmersiveDarkMode, ref dark, sizeof(int));
            if (result != 0)
            {
                DwmSetWindowAttribute(form.Handle, UseImmersiveDarkModeLegacy, ref dark, sizeof(int));
            }
        }

        /// <summary>
        /// Styles a DataGridView with Zinc tokens, clean row spacing, and optional score progress bar painting.
        /// </summary>
        public static void StyleDataGridView(DataGridView grid, bool attachScoreBarPainter = false)
        {
            if (grid == null)
            {
                return;
            }

            EnableDoubleBuffering(grid);

            grid.BackgroundColor = SurfaceCard;
            grid.GridColor = BorderLine;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToResizeRows = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            if (grid.ColumnHeadersHeight < 36)
            {
                grid.ColumnHeadersHeight = 36;
            }
            if (grid.RowTemplate.Height < 32)
            {
                grid.RowTemplate.Height = 32;
            }

            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            headerStyle.BackColor = SurfaceMuted;
            headerStyle.ForeColor = TextSecondary;
            headerStyle.SelectionBackColor = SurfaceMuted;
            headerStyle.SelectionForeColor = TextSecondary;
            headerStyle.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            headerStyle.Padding = new Padding(8, 6, 8, 6);
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle = headerStyle;

            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            cellStyle.BackColor = SurfaceCard;
            cellStyle.ForeColor = TextPrimary;
            cellStyle.SelectionBackColor = AccentSoft;
            cellStyle.SelectionForeColor = TextPrimary;
            cellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            cellStyle.Padding = new Padding(8, 4, 8, 4);
            grid.DefaultCellStyle = cellStyle;

            DataGridViewCellStyle altStyle = new DataGridViewCellStyle();
            altStyle.BackColor = _isDark ? Color.FromArgb(20, 20, 24) : Color.FromArgb(249, 250, 251);
            altStyle.ForeColor = TextPrimary;
            altStyle.SelectionBackColor = AccentSoft;
            altStyle.SelectionForeColor = TextPrimary;
            grid.AlternatingRowsDefaultCellStyle = altStyle;

            if (attachScoreBarPainter)
            {
                object marker;
                if (!_paintedGrids.TryGetValue(grid, out marker))
                {
                    _paintedGrids.Add(grid, new object());
                    grid.CellPainting += OnScoreBarCellPainting;
                }
            }
        }

        /// <summary>
        /// Styles a WinForms Button using Zinc design system variants: "primary", "secondary", "ghost", or "danger".
        /// </summary>
        public static void StyleButton(Button button, string variant = "secondary")
        {
            if (button == null)
            {
                return;
            }

            string normalized = string.IsNullOrWhiteSpace(variant)
                ? "secondary"
                : variant.Trim().ToLowerInvariant();

            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;

            if (normalized == "primary")
            {
                button.BackColor = AccentPrimary;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.BorderColor = AccentPrimary;
                button.FlatAppearance.MouseOverBackColor = AccentHover;
                button.FlatAppearance.MouseDownBackColor = AccentHover;
            }
            else if (normalized == "danger")
            {
                Color solid = _isDark ? DarkDangerSolid : LightDangerSolid;
                Color hover = _isDark ? DarkDangerSolidHover : LightDangerSolidHover;
                button.BackColor = solid;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.BorderColor = solid;
                button.FlatAppearance.MouseOverBackColor = hover;
                button.FlatAppearance.MouseDownBackColor = hover;
            }
            else if (normalized == "ghost")
            {
                button.BackColor = Color.Transparent;
                button.ForeColor = TextSecondary;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.BorderColor = SurfaceMuted;
                button.FlatAppearance.MouseOverBackColor = SurfaceMuted;
                button.FlatAppearance.MouseDownBackColor = BorderLine;
            }
            else
            {
                button.BackColor = SurfaceCard;
                button.ForeColor = TextPrimary;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = BorderLine;
                button.FlatAppearance.MouseOverBackColor = SurfaceMuted;
                button.FlatAppearance.MouseDownBackColor = BorderLine;
            }
        }
        #endregion

        #region PRIVATE HELPERS
        private static void ApplyControlThemeRecursive(Control control)
        {
            if (control == null)
            {
                return;
            }

            C_Modern_Card card = control as C_Modern_Card;
            if (card != null)
            {
                card.ApplyTheme();
                foreach (Control child in control.Controls)
                {
                    ApplyControlThemeRecursive(child);
                }
                return;
            }

            C_Badge_Pill pill = control as C_Badge_Pill;
            if (pill != null)
            {
                pill.ApplyTheme();
                return;
            }

            C_Toast_Banner toast = control as C_Toast_Banner;
            if (toast != null)
            {
                toast.ApplyTheme();
                return;
            }

            string tag = control.Tag as string;
            string tagLower = tag != null ? tag.Trim().ToLowerInvariant() : string.Empty;

            if (control is DataGridView)
            {
                StyleDataGridView((DataGridView)control, false);
                return;
            }

            if (control is Button)
            {
                string variant = "secondary";
                if (tagLower == "primary" || tagLower == "secondary" || tagLower == "ghost" || tagLower == "danger")
                {
                    variant = tagLower;
                }
                StyleButton((Button)control, variant);
                return;
            }

            if (control is TextBox || control is MaskedTextBox || control is RichTextBox)
            {
                control.BackColor = InputBg;
                control.ForeColor = TextPrimary;
                TextBox tb = control as TextBox;
                if (tb != null && tb.BorderStyle == BorderStyle.Fixed3D)
                {
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                return;
            }

            if (control is ComboBox || control is NumericUpDown || control is ListBox)
            {
                control.BackColor = InputBg;
                control.ForeColor = TextPrimary;
                ApplyNativeControlTheme(control);
                return;
            }

            if (control is LinkLabel)
            {
                LinkLabel link = (LinkLabel)control;
                link.LinkColor = AccentPrimary;
                link.ActiveLinkColor = AccentHover;
                link.VisitedLinkColor = AccentPrimary;
                link.DisabledLinkColor = TextMuted;
                link.BackColor = Color.Transparent;
                return;
            }

            if (control is Label)
            {
                if (tagLower == "muted" || tagLower == "caption" || tagLower == "eyebrow")
                {
                    control.ForeColor = TextMuted;
                }
                else if (tagLower == "secondary")
                {
                    control.ForeColor = TextSecondary;
                }
                else if (tagLower == "accent")
                {
                    control.ForeColor = AccentPrimary;
                }
                else
                {
                    control.ForeColor = TextPrimary;
                }
                return;
            }

            if (control is CheckBox || control is RadioButton)
            {
                control.BackColor = Color.Transparent;
                control.ForeColor = TextPrimary;
                ApplyNativeControlTheme(control);
                return;
            }

            if (control is TrackBar || control is ProgressBar)
            {
                control.BackColor = SurfaceCard;
                ApplyNativeControlTheme(control);
                return;
            }

            if (control is GroupBox)
            {
                control.BackColor = SurfaceCard;
                control.ForeColor = TextPrimary;
            }
            else if (control is Panel || control is TableLayoutPanel)
            {
                EnableDoubleBuffering(control);
                if (tagLower == "card")
                {
                    control.BackColor = SurfaceCard;
                }
                else if (tagLower == "muted")
                {
                    control.BackColor = SurfaceMuted;
                }
                else if (control.BackColor != Color.Transparent)
                {
                    control.BackColor = CanvasBg;
                }
                control.ForeColor = TextPrimary;
            }

            foreach (Control child in control.Controls)
            {
                ApplyControlThemeRecursive(child);
            }
        }

        private static void ApplyNativeControlTheme(Control control)
        {
            object marker;
            if (!_nativeThemeHooks.TryGetValue(control, out marker))
            {
                _nativeThemeHooks.Add(control, new object());
                control.HandleCreated += delegate { SetNativeControlTheme(control); };
            }

            SetNativeControlTheme(control);
        }

        private static void SetNativeControlTheme(Control control)
        {
            if (!control.IsHandleCreated || !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            {
                return;
            }

            // Preserve Windows' accessibility palette; DarkMode_Explorer otherwise styles
            // common-control parts (including dropdowns and scrollbars) to match the app.
            string themeName = _isDark && !SystemInformation.HighContrast ? "DarkMode_Explorer" : null;
            SetWindowTheme(control.Handle, themeName, null);
            control.Invalidate();
        }

        private static void OnScoreBarCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridView grid = sender as DataGridView;
            if (grid == null || e.ColumnIndex >= grid.Columns.Count)
            {
                return;
            }

            DataGridViewColumn col = grid.Columns[e.ColumnIndex];
            string name = (col.Name ?? string.Empty).ToLowerInvariant();
            string header = (col.HeaderText ?? string.Empty).ToLowerInvariant();
            if (name.IndexOf("score", StringComparison.Ordinal) < 0 &&
                header.IndexOf("score", StringComparison.Ordinal) < 0)
            {
                return;
            }

            double numericValue;
            if (!TryParseScoreValue(e.Value, out numericValue))
            {
                return;
            }

            double clamped = Math.Max(0.0, Math.Min(100.0, numericValue));
            bool isSelected = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;

            Color rowBg = isSelected
                ? e.CellStyle.SelectionBackColor
                : ((e.RowIndex % 2 == 1) ? grid.AlternatingRowsDefaultCellStyle.BackColor : e.CellStyle.BackColor);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush bgBrush = new SolidBrush(rowBg))
            {
                e.Graphics.FillRectangle(bgBrush, e.CellBounds);
            }

            using (Pen gridPen = new Pen(BorderLine, 1f))
            {
                e.Graphics.DrawLine(gridPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
            }

            int padX = 10;
            int barHeight = 8;
            int labelWidth = 42;
            int barWidth = Math.Max(24, e.CellBounds.Width - (padX * 2) - labelWidth - 6);
            int barX = e.CellBounds.Left + padX;
            int barY = e.CellBounds.Top + ((e.CellBounds.Height - barHeight) / 2);

            Rectangle trackRect = new Rectangle(barX, barY, barWidth, barHeight);
            using (GraphicsPath trackPath = CreateRoundedRectPath(trackRect, 4))
            using (SolidBrush trackBrush = new SolidBrush(SurfaceMuted))
            {
                e.Graphics.FillPath(trackBrush, trackPath);
            }

            int fillWidth = (int)Math.Round(barWidth * (clamped / 100.0));
            if (fillWidth > 0)
            {
                Rectangle fillRect = new Rectangle(barX, barY, Math.Max(4, fillWidth), barHeight);
                Color barColor;
                if (clamped >= 75.0)
                {
                    barColor = ColorTranslator.FromHtml("#16A34A");
                }
                else if (clamped >= 45.0)
                {
                    barColor = AccentPrimary;
                }
                else
                {
                    barColor = ColorTranslator.FromHtml("#DC2626");
                }

                using (GraphicsPath fillPath = CreateRoundedRectPath(fillRect, 4))
                using (SolidBrush fillBrush = new SolidBrush(barColor))
                {
                    e.Graphics.FillPath(fillBrush, fillPath);
                }
            }

            Rectangle textRect = new Rectangle(barX + barWidth + 6, e.CellBounds.Top, labelWidth, e.CellBounds.Height);
            string labelText = string.Format(CultureInfo.InvariantCulture, "{0:0}%", clamped);
            TextRenderer.DrawText(
                e.Graphics,
                labelText,
                e.CellStyle.Font ?? grid.Font,
                textRect,
                TextPrimary,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }

        private static bool TryParseScoreValue(object value, out double score)
        {
            score = 0.0;
            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            if (value is int)
            {
                score = (int)value;
                return true;
            }

            if (value is double)
            {
                score = (double)value;
                return true;
            }

            if (value is float)
            {
                score = (float)value;
                return true;
            }

            if (value is decimal)
            {
                score = (double)(decimal)value;
                return true;
            }

            string text = value.ToString();
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim().TrimEnd('%').Trim();
            return double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out score);
        }

        internal static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;
            if (diameter <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
        #endregion
    }
    #endregion
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AntigravityAccountSwitcherPortable
{
    internal enum ButtonTone { Primary, Outline, Quiet, Profile, Caption }
    internal enum Symbol { None, Add, Arrow, More, Minimize, Close, Settings, Exit, Check }

    internal sealed class SoftButton : Button
    {
        private static readonly Font ButtonFont = SwitcherAppearance.LabelFont(10, true);
        private readonly ButtonTone tone;
        private readonly Symbol symbol;
        private bool hovered;
        private bool pressed;

        internal string ProfileName { get; set; }

        internal SoftButton(string text, ButtonTone tone, Symbol symbol)
        {
            this.tone = tone;
            this.symbol = symbol;
            Text = text;
            AccessibleName = text;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = ButtonFont;
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovered = false; pressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = e.Button == MouseButtons.Left; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnMouseCaptureChanged(EventArgs e) { pressed = false; Invalidate(); base.OnMouseCaptureChanged(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;
            canvas.Clear(Parent == null ? SwitcherAppearance.Background : Parent.BackColor);
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = canvas.DpiX / 96F;
            if (tone == ButtonTone.Caption)
            {
                PaintCaption(canvas, scale);
                return;
            }
            int offset = pressed && Enabled ? (int)Math.Ceiling(scale) : 0;
            var body = Rectangle.FromLTRB(1, 1 + offset, Width - 2, Height - 2);
            bool primary = tone == ButtonTone.Primary;
            bool selected = Enabled && (hovered || pressed || Focused && ShowFocusCues);
            bool rtl = RightToLeft == RightToLeft.Yes;
            Color fill = primary ? SwitcherAppearance.Accent : SwitcherAppearance.Surface;
            Color ink = primary ? SwitcherAppearance.OnAccent : SwitcherAppearance.Foreground;
            Color border = SwitcherAppearance.Line;

            if (!Enabled)
            {
                fill = SwitcherAppearance.Wash;
                ink = SwitcherAppearance.Secondary;
            }
            else if (selected)
            {
                fill = primary ? SwitcherAppearance.AccentHover : SwitcherAppearance.Selection;
                border = SwitcherAppearance.Focus;
            }

            if (tone != ButtonTone.Quiet || selected)
            {
                SwitcherAppearance.PaintRounded(canvas, body, (int)(13 * scale), fill,
                    primary ? Color.Empty : border);
            }
            if (Focused && ShowFocusCues)
            {
                SwitcherAppearance.PaintRounded(canvas, Rectangle.Inflate(body, -2, -2), (int)(11 * scale),
                    Color.Empty, primary ? SwitcherAppearance.OnAccent : SwitcherAppearance.Accent);
            }

            if (tone == ButtonTone.Profile)
            {
                SwitcherAppearance.DrawProfile(canvas, body, ProfileName, Font, rtl, Symbol.Arrow);
                return;
            }

            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            int iconSize = (int)(16 * scale);
            if (symbol == Symbol.None)
            {
                TextRenderer.DrawText(canvas, Text, Font, body, ink, flags | TextFormatFlags.HorizontalCenter);
                return;
            }
            if (string.IsNullOrEmpty(Text))
            {
                SwitcherAppearance.DrawSymbol(canvas, symbol, new Rectangle(
                    body.Left + (body.Width - iconSize) / 2, body.Top + (body.Height - iconSize) / 2, iconSize, iconSize), ink, rtl);
                return;
            }

            int gap = (int)(8 * scale);
            int padding = (int)(9 * scale);
            int textWidth = Math.Min(TextRenderer.MeasureText(canvas, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width,
                Math.Max(0, body.Width - iconSize - gap - padding * 2));
            int contentWidth = textWidth + gap + iconSize;
            int left = body.Left + (body.Width - contentWidth) / 2;
            int iconLeft = rtl ? left + textWidth + gap : left;
            var textBounds = new Rectangle(rtl ? left : left + iconSize + gap, body.Top, textWidth, body.Height);
            SwitcherAppearance.DrawSymbol(canvas, symbol, new Rectangle(iconLeft,
                body.Top + (body.Height - iconSize) / 2, iconSize, iconSize), ink, rtl);
            TextRenderer.DrawText(canvas, Text, Font, textBounds, ink, flags | TextFormatFlags.NoPadding |
                (rtl ? TextFormatFlags.Right : TextFormatFlags.Left));
        }

        private void PaintCaption(Graphics canvas, float scale)
        {
            bool focus = Focused && ShowFocusCues;
            bool highlight = hovered || pressed || focus;
            bool close = symbol == Symbol.Close;
            Color ink = SwitcherAppearance.Foreground;
            if (highlight)
            {
                int inset = (int)Math.Round(3 * scale);
                Rectangle background = Rectangle.Inflate(ClientRectangle, -inset, -inset);
                Color fill = close ? SwitcherAppearance.CaptionCloseFill : SwitcherAppearance.Selection;
                ink = close ? SwitcherAppearance.CaptionCloseInk : ink;
                SwitcherAppearance.PaintRounded(canvas, background, (int)Math.Round(9 * scale), fill,
                    focus ? SwitcherAppearance.Accent : Color.Empty);
            }

            int size = (int)Math.Round(15 * scale);
            int shift = pressed && hovered ? (int)Math.Round(scale) : 0;
            SwitcherAppearance.DrawSymbol(canvas, symbol,
                new Rectangle((Width - size) / 2, (Height - size) / 2 + shift, size, size), ink, false);
        }
    }

    internal static class SwitcherAppearance
    {
        private static readonly bool HighContrast = SystemInformation.HighContrast;
        internal static readonly Color Background = ColorFor(Color.FromArgb(250, 249, 246), SystemColors.Window);
        internal static readonly Color Surface = ColorFor(Color.White, SystemColors.Window);
        internal static readonly Color Foreground = ColorFor(Color.FromArgb(37, 33, 48), SystemColors.WindowText);
        internal static readonly Color Secondary = ColorFor(Color.FromArgb(99, 91, 114), SystemColors.WindowText);
        internal static readonly Color Wash = ColorFor(Color.FromArgb(246, 242, 238), SystemColors.Control);
        internal static readonly Color Line = ColorFor(Color.FromArgb(231, 225, 234), SystemColors.WindowText);
        internal static readonly Color Selection = ColorFor(Color.FromArgb(242, 237, 255), SystemColors.Control);
        internal static readonly Color Focus = ColorFor(Color.FromArgb(164, 145, 223), SystemColors.Highlight);
        internal static readonly Color Accent = ColorFor(Color.FromArgb(91, 63, 185), SystemColors.Highlight);
        internal static readonly Color AccentHover = ColorFor(Color.FromArgb(77, 51, 163), SystemColors.Highlight);
        internal static readonly Color OnAccent = ColorFor(Color.White, SystemColors.HighlightText);
        internal static readonly Color CaptionCloseFill = ColorFor(Color.FromArgb(252, 232, 235), SystemColors.Control);
        internal static readonly Color CaptionCloseInk = ColorFor(Color.FromArgb(143, 35, 53), SystemColors.ControlText);

        private static Color ColorFor(Color normal, Color accessible) { return HighContrast ? accessible : normal; }

        internal static Font LabelFont(float size, bool strong)
        {
            return new Font(strong ? "Segoe UI Semibold" : "Segoe UI", size);
        }

        internal static float SystemScale()
        {
            using (Graphics display = Graphics.FromHwnd(IntPtr.Zero))
            {
                return display.DpiX / 96F;
            }
        }

        internal static void ScaleChildren(Control parent, float factor)
        {
            foreach (Control child in parent.Controls)
            {
                Rectangle bounds = child.Bounds;
                child.Bounds = Rectangle.Round(new RectangleF(
                    bounds.X * factor, bounds.Y * factor, bounds.Width * factor, bounds.Height * factor));
                ScaleChildren(child, factor);
            }
        }

        internal static Button MakeButton(string text, Rectangle bounds, bool primary)
        {
            return new SoftButton(text, primary ? ButtonTone.Primary : ButtonTone.Outline, Symbol.None) { Bounds = bounds };
        }

        internal static Label MakeLabel(string text, Rectangle bounds, float pointSize, Color color, bool strong)
        {
            return new Label
            {
                Text = text, Bounds = bounds, Font = LabelFont(pointSize, strong), ForeColor = color,
                BackColor = Color.Transparent, AutoEllipsis = true, UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft
            };
        }

        internal static ContextMenuStrip CreateMenu()
        {
            return new ContextMenuStrip
            {
                BackColor = Surface, ForeColor = Foreground, Renderer = new ToolStripProfessionalRenderer(new MenuColors()),
                ShowImageMargin = false, ShowCheckMargin = true, Padding = new Padding(5)
            };
        }

        private sealed class MenuColors : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Surface; } }
            public override Color MenuBorder { get { return Line; } }
            public override Color MenuItemBorder { get { return Focus; } }
            public override Color MenuItemSelected { get { return Selection; } }
            public override Color ImageMarginGradientBegin { get { return Surface; } }
            public override Color ImageMarginGradientMiddle { get { return Surface; } }
            public override Color ImageMarginGradientEnd { get { return Surface; } }
        }

        internal static GraphicsPath Rounded(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (diameter < 2)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void PaintRounded(Graphics canvas, Rectangle bounds, int radius, Color fill, Color outline)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }
            using (GraphicsPath path = Rounded(bounds, radius))
            {
                if (!fill.IsEmpty)
                {
                    using (var brush = new SolidBrush(fill)) { canvas.FillPath(brush, path); }
                }
                if (!outline.IsEmpty)
                {
                    using (var pen = new Pen(outline)) { canvas.DrawPath(pen, path); }
                }
            }
        }

        internal static void DrawProfile(Graphics canvas, Rectangle row, string account, Font font, bool rtl, Symbol end)
        {
            if (string.IsNullOrEmpty(account))
            {
                return;
            }
            float scale = canvas.DpiX / 96F;
            int badge = (int)(30 * scale);
            int inset = (int)(11 * scale);
            var avatar = new Rectangle(rtl ? row.Right - inset - badge : row.Left + inset,
                row.Top + (row.Height - badge) / 2, badge, badge);
            int dash = account.LastIndexOf('-');
            char initial = char.ToUpperInvariant(account[dash + 1 < account.Length ? dash + 1 : 0]);
            bool alternate = initial % 2 == 0;
            Color chip = alternate ? ColorFor(Color.FromArgb(222, 243, 233), SystemColors.Control)
                : ColorFor(Color.FromArgb(233, 225, 255), SystemColors.Control);
            Color chipInk = alternate ? ColorFor(Color.FromArgb(37, 101, 78), SystemColors.ControlText) : Foreground;
            PaintRounded(canvas, avatar, (int)(11 * scale), chip, Color.Empty);
            var centered = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(canvas, initial.ToString(), font, avatar, chipInk, centered);

            int reserve = (int)(38 * scale);
            int nameStart = inset + badge + (int)(11 * scale);
            var name = new Rectangle(row.Left + (rtl ? reserve : nameStart), row.Top,
                Math.Max(0, row.Width - nameStart - reserve), row.Height);
            TextRenderer.DrawText(canvas, account, font, name, Foreground, TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (rtl ? TextFormatFlags.Right : TextFormatFlags.Left));

            int glyphSize = (int)(16 * scale);
            var glyph = new Rectangle(rtl ? row.Left + inset : row.Right - inset - glyphSize,
                row.Top + (row.Height - glyphSize) / 2, glyphSize, glyphSize);
            DrawSymbol(canvas, end, glyph, end == Symbol.Check ? Accent : Secondary, rtl);
        }

        internal static void DrawSymbol(Graphics canvas, Symbol symbol, Rectangle bounds, Color ink, bool rtl)
        {
            if (symbol == Symbol.None)
            {
                return;
            }
            GraphicsState state = canvas.Save();
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            canvas.TranslateTransform(bounds.Left, bounds.Top);
            canvas.ScaleTransform(bounds.Width / 16F, bounds.Height / 16F);
            if (rtl && (symbol == Symbol.Arrow || symbol == Symbol.Exit))
            {
                canvas.TranslateTransform(16, 0);
                canvas.ScaleTransform(-1, 1);
            }
            using (var pen = new Pen(ink, 1.55F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                switch (symbol)
                {
                    case Symbol.Add:
                        canvas.DrawLine(pen, 3, 8, 13, 8); canvas.DrawLine(pen, 8, 3, 8, 13); break;
                    case Symbol.Arrow:
                        canvas.DrawLine(pen, 2.5F, 8, 13, 8); canvas.DrawLines(pen, new Point[] { new Point(9, 4), new Point(13, 8), new Point(9, 12) }); break;
                    case Symbol.More:
                        using (var brush = new SolidBrush(ink))
                        {
                            for (int x = 2; x <= 12; x += 5) { canvas.FillEllipse(brush, x, 7, 2, 2); }
                        }
                        break;
                    case Symbol.Minimize:
                        canvas.DrawLine(pen, 3, 8, 13, 8); break;
                    case Symbol.Close:
                        canvas.DrawLine(pen, 4, 4, 12, 12); canvas.DrawLine(pen, 4, 12, 12, 4); break;
                    case Symbol.Settings:
                        canvas.DrawLine(pen, 2, 5, 14, 5); canvas.DrawLine(pen, 2, 11, 14, 11);
                        canvas.DrawLine(pen, 6, 3, 6, 7); canvas.DrawLine(pen, 10, 9, 10, 13); break;
                    case Symbol.Exit:
                        canvas.DrawLines(pen, new Point[] { new Point(7, 2), new Point(3, 2), new Point(3, 14), new Point(7, 14) });
                        canvas.DrawLine(pen, 6, 8, 14, 8); canvas.DrawLines(pen, new Point[] { new Point(11, 5), new Point(14, 8), new Point(11, 11) }); break;
                    case Symbol.Check:
                        canvas.DrawLines(pen, new Point[] { new Point(3, 8), new Point(6, 11), new Point(13, 4) }); break;
                }
            }
            canvas.Restore(state);
        }

        internal static Bitmap CreateGlyph(int size)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics canvas = Graphics.FromImage(bitmap))
            {
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.ScaleTransform(size / 32F, size / 32F);
                PaintRounded(canvas, new Rectangle(1, 1, 30, 30), 11, Accent, Color.Empty);
                using (var pen = new Pen(OnAccent, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                using (var dot = new SolidBrush(Color.FromArgb(186, 248, 217)))
                {
                    canvas.DrawLines(pen, new Point[] { new Point(7, 12), new Point(21, 12), new Point(17, 8) });
                    canvas.DrawLines(pen, new Point[] { new Point(25, 20), new Point(11, 20), new Point(15, 24) });
                    canvas.FillEllipse(dot, 23, 6, 4, 4);
                }
            }
            return bitmap;
        }

        internal static Icon CreateIcon()
        {
            using (Bitmap glyph = CreateGlyph(32))
            {
                IntPtr handle = glyph.GetHicon();
                try
                {
                    using (Icon borrowed = Icon.FromHandle(handle)) { return (Icon)borrowed.Clone(); }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr handle);
    }

    internal abstract class RoundedWindow : Form
    {
        protected readonly float DisplayScale;

        protected RoundedWindow()
        {
            DisplayScale = SwitcherAppearance.SystemScale();
            SuspendLayout();
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
        }

        protected void ApplyInitialScale()
        {
            SwitcherAppearance.ScaleChildren(this, DisplayScale);
            ClientSize = new Size(Pixels(ClientSize.Width), Pixels(ClientSize.Height));
            ResumeLayout(true);
        }

        protected int Pixels(int value)
        {
            return (int)Math.Round(value * DisplayScale);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int DropShadow = 0x00020000;
                CreateParams parameters = base.CreateParams;
                parameters.ClassStyle |= DropShadow;
                return parameters;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
            {
                return;
            }
            using (GraphicsPath shape = SwitcherAppearance.Rounded(ClientRectangle, Pixels(20)))
            {
                Region old = Region;
                Region = new Region(shape);
                if (old != null)
                {
                    old.Dispose();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            SwitcherAppearance.PaintRounded(e.Graphics,
                Rectangle.Inflate(ClientRectangle, -1, -1),
                (int)(20 * e.Graphics.DpiX / 96F), Color.Empty, SwitcherAppearance.Line);
        }
    }
}

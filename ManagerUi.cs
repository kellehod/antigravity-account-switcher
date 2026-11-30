using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AntigravityAccountSwitcherPortable
{
    internal sealed partial class MainForm
    {
        private readonly ListBox accountsList;
        private readonly Label emptyState;
        private readonly LocalizedLabel statusLabel;
        private readonly Button launchButton;
        private readonly ToolStripMenuItem shortcutItem;
        private readonly ToolStripMenuItem deleteItem;
        private readonly ToolStripMenuItem installItem;
        private readonly ContextMenuStrip actions;
        private readonly Bitmap brand;
        internal bool AccountActionInProgress { get; private set; }

        internal MainForm(Icon icon, Action<string> changeLanguage)
        {
            Text = "Antigravity Account Switcher";
            Icon = icon;
            Font = SwitcherAppearance.LabelFont(10, false);
            ClientSize = new Size(612, 502);
            BackColor = SwitcherAppearance.Background;
            ForeColor = SwitcherAppearance.Foreground;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;

            var caption = new Panel { Bounds = new Rectangle(20, 10, 434, 42) };
            brand = SwitcherAppearance.CreateGlyph(Pixels(27));
            var mark = new PictureBox
            {
                Image = brand, SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(8, 7, 27, 27)
            };
            var appName = SwitcherAppearance.MakeLabel("Antigravity Account Switcher", new Rectangle(45, 2, 377, 38),
                10, SwitcherAppearance.Foreground, true);
            caption.Controls.AddRange(new Control[] { mark, appName });
            foreach (Control dragSurface in new Control[] { caption, mark, appName })
            {
                dragSurface.MouseDown += MoveWindow;
            }

            var more = CaptionButton(Symbol.More, 0, TrayText.Get("More options", "خيارات إضافية", "更多选项"));
            var minimize = CaptionButton(Symbol.Minimize, 1, TrayText.Get("Minimize", "تصغير", "最小化"));
            var close = CaptionButton(Symbol.Close, 2, TrayText.Get("Hide to tray", "إخفاء إلى منطقة الإعلام", "收起到托盘"));
            minimize.Click += delegate { WindowState = FormWindowState.Minimized; };
            close.Click += delegate { Close(); };

            actions = SwitcherAppearance.CreateMenu();
            shortcutItem = ActionItem("إنشاء اختصار للحساب", CreateSelectedShortcut);
            deleteItem = ActionItem("حذف الحساب المحفوظ", DeleteSelectedAccount);
            installItem = ActionItem("تثبيت على هذا الكمبيوتر", InstallLocally);
            var language = new ToolStripMenuItem(TrayText.Get("Language", "اللغة", "语言"));
            AddLanguage(language, "简体中文", "zh", changeLanguage);
            AddLanguage(language, "English", "en", changeLanguage);
            AddLanguage(language, "العربية", "ar", changeLanguage);
            actions.Items.AddRange(new ToolStripItem[]
            {
                shortcutItem, deleteItem, new ToolStripSeparator(), language, ActionItem("تحديث القائمة", RefreshAccounts),
                ActionItem("طريقة الاستخدام", ShowHelp), installItem
            });
            actions.RightToLeft = Localization.IsArabic ? RightToLeft.Yes : RightToLeft.No;
            more.Click += delegate { ShowActions(more); };

            var banner = new AccountBanner { Bounds = new Rectangle(28, 64, 556, 128) };
            int captionX = Localization.IsArabic ? 199 : 23;
            banner.Controls.Add(SwitcherAppearance.MakeLabel(
                TrayText.Get("Switch accounts", "تبديل الحسابات", "切换账号"),
                new Rectangle(captionX, 22, 328, 45), 23, SwitcherAppearance.Foreground, true));
            banner.Controls.Add(SwitcherAppearance.MakeLabel(
                TrayText.Get("Pick a profile here or from the system tray.", "اختر حسابًا هنا أو من منطقة الإعلام.", "在这里或任务栏托盘中选择一个账号。"),
                new Rectangle(captionX + 2, 72, 328, 30), 10, SwitcherAppearance.Secondary, false));

            var heading = SwitcherAppearance.MakeLabel(Localization.TranslateText("الحسابات المحفوظة"),
                new Rectangle(28, 209, 290, 41), 12, SwitcherAppearance.Foreground, true);
            var add = new SoftButton(TrayText.Get("Add account", "إضافة حساب", "添加账号"), ButtonTone.Outline, Symbol.Add)
            {
                Bounds = new Rectangle(440, 205, 144, 45), TabIndex = 0
            };
            add.Click += delegate { AddAccount(); };

            accountsList = new ListBox
            {
                Bounds = new Rectangle(28, 260, 556, 157), TabIndex = 1, AccessibleName = heading.Text,
                BackColor = SwitcherAppearance.Background, ForeColor = SwitcherAppearance.Foreground,
                BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed,
                IntegralHeight = false, ItemHeight = 52
            };
            accountsList.DrawItem += DrawAccount;
            accountsList.DoubleClick += delegate
            {
                if (accountsList.IndexFromPoint(accountsList.PointToClient(Cursor.Position)) >= 0)
                {
                    LaunchSelectedAccount();
                }
            };
            accountsList.SelectedIndexChanged += delegate { UpdateButtons(); };
            emptyState = SwitcherAppearance.MakeLabel(
                TrayText.Get("Add an account to start switching.", "أضف حسابًا لتبدأ التبديل.", "添加第一个账号，即可开始切换。"),
                accountsList.Bounds, 10, SwitcherAppearance.Secondary, false);
            emptyState.TextAlign = ContentAlignment.MiddleCenter;
            emptyState.BackColor = SwitcherAppearance.Surface;
            emptyState.SizeChanged += delegate { SetEmptyStateShape(); };
            SetEmptyStateShape();

            var statusDot = new StatusDot { Bounds = new Rectangle(30, 452, 9, 9) };
            statusLabel = new LocalizedLabel
            {
                Bounds = new Rectangle(45, 435, 321, 42), AutoEllipsis = true,
                ForeColor = SwitcherAppearance.Secondary, TextAlign = ContentAlignment.MiddleLeft
            };
            launchButton = new SoftButton(TrayText.Get("Switch to selected", "تبديل إلى الحساب المحدد", "切换到所选账号"),
                ButtonTone.Primary, Symbol.Arrow)
            {
                Bounds = new Rectangle(386, 433, 198, 47), TabIndex = 2
            };
            launchButton.Click += delegate { LaunchSelectedAccount(); };

            Controls.AddRange(new Control[]
            {
                caption, more, minimize, close, banner, heading, add, accountsList, emptyState, statusDot, statusLabel, launchButton
            });
            Localization.Apply(this);
            ApplyInitialScale();
            AcceptButton = launchButton;
            UpdateInstallationStatus();
            SetAccounts(new string[0]);
        }

        private void SetEmptyStateShape()
        {
            using (GraphicsPath path = SwitcherAppearance.Rounded(emptyState.ClientRectangle, Pixels(16)))
            {
                Region old = emptyState.Region;
                emptyState.Region = new Region(path);
                if (old != null)
                {
                    old.Dispose();
                }
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            accountsList.ItemHeight = Pixels(52);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int SystemMenu = 0x00080000;
                const int MinimizeBox = 0x00020000;
                CreateParams parameters = base.CreateParams;
                parameters.Style |= SystemMenu | MinimizeBox;
                return parameters;
            }
        }

        private Button CaptionButton(Symbol symbol, int index, string description)
        {
            return new SoftButton("", ButtonTone.Caption, symbol)
            {
                Bounds = new Rectangle(466 + index * 40, 13, 36, 36),
                AccessibleName = description,
                TabIndex = 10 + index
            };
        }

        private void ShowActions(Control button)
        {
            bool rtl = Localization.IsArabic;
            actions.Show(button, new Point(rtl ? 0 : button.Width, button.Height + Pixels(4)),
                rtl ? ToolStripDropDownDirection.BelowRight : ToolStripDropDownDirection.BelowLeft);
        }

        private static ToolStripMenuItem ActionItem(string label, Action action)
        {
            return new ToolStripMenuItem(Localization.TranslateText(label), null, delegate { action(); });
        }

        private void AddLanguage(ToolStripMenuItem menu, string text, string value, Action<string> changeLanguage)
        {
            menu.DropDownItems.Add(new ToolStripMenuItem(text, null, delegate
            {
                if (Localization.Language != value)
                {
                    BeginInvoke((MethodInvoker)delegate { changeLanguage(value); });
                }
            }) { Checked = Localization.Language == value });
        }

        private void DrawAccount(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var background = new SolidBrush(SwitcherAppearance.Background))
            {
                e.Graphics.FillRectangle(background, e.Bounds);
            }
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Rectangle row = Rectangle.Inflate(e.Bounds, -1, -3);
            int corner = (int)(13 * e.Graphics.DpiX / 96F);
            SwitcherAppearance.PaintRounded(e.Graphics, row, corner,
                selected ? SwitcherAppearance.Selection : SwitcherAppearance.Surface,
                selected ? SwitcherAppearance.Focus : SwitcherAppearance.Line);
            SwitcherAppearance.DrawProfile(e.Graphics, row, (string)accountsList.Items[e.Index], accountsList.Font,
                Localization.IsArabic, selected ? Symbol.Check : Symbol.None);
            if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
            {
                SwitcherAppearance.PaintRounded(e.Graphics, Rectangle.Inflate(row, -3, -3), corner - 2,
                    Color.Empty, SwitcherAppearance.Accent);
            }
        }

        private void MoveWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0x00A1, new IntPtr(2), IntPtr.Zero); // WM_NCLBUTTONDOWN, HTCAPTION
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                actions.Dispose();
                brand.Dispose();
            }
            base.Dispose(disposing);
        }

        private void RunAccountAction(Action action)
        {
            if (AccountActionInProgress)
            {
                return;
            }
            AccountActionInProgress = true;
            try
            {
                action();
            }
            finally
            {
                AccountActionInProgress = false;
            }
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

        private sealed class StatusDot : Control
        {
            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color color = SystemInformation.HighContrast ? SystemColors.WindowText : Color.FromArgb(39, 126, 98);
                using (var brush = new SolidBrush(color))
                {
                    e.Graphics.FillEllipse(brush, ClientRectangle);
                }
            }
        }

        private sealed class AccountBanner : Panel
        {
            internal AccountBanner()
            {
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var canvas = e.Graphics;
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle area = Rectangle.Inflate(ClientRectangle, -1, -1);
                if (SystemInformation.HighContrast)
                {
                    SwitcherAppearance.PaintRounded(canvas, area, 20, SystemColors.Window, SystemColors.WindowText);
                    return;
                }
                SwitcherAppearance.PaintRounded(canvas, area, 20, Color.FromArgb(243, 238, 252), Color.Empty);
                GraphicsState state = canvas.Save();
                float scale = Width / 556F;
                canvas.TranslateTransform(Localization.IsArabic ? 28 * scale : Width - 185 * scale, 0);
                canvas.ScaleTransform(scale, scale);
                using (var ring = new Pen(Color.FromArgb(216, 203, 247), 1.2F))
                using (var peach = new SolidBrush(Color.FromArgb(255, 218, 186)))
                using (var mint = new SolidBrush(Color.FromArgb(173, 222, 202)))
                {
                    canvas.DrawEllipse(ring, 3, 20, 150, 87);
                    canvas.DrawEllipse(ring, 16, 29, 126, 68);
                    canvas.FillEllipse(peach, 20, 29, 12, 12);
                    canvas.FillEllipse(mint, 135, 91, 10, 10);
                    DrawTile(canvas, new Point(110, 66), 14, Color.FromArgb(219, 244, 230), Symbol.Check, Color.FromArgb(32, 110, 80));
                    DrawTile(canvas, new Point(67, 61), -13, Color.White, Symbol.Arrow, SwitcherAppearance.Accent);
                }
                canvas.Restore(state);
            }

            private static void DrawTile(Graphics canvas, Point center, float angle, Color fill, Symbol symbol, Color ink)
            {
                GraphicsState state = canvas.Save();
                canvas.TranslateTransform(center.X, center.Y);
                canvas.RotateTransform(angle);
                SwitcherAppearance.PaintRounded(canvas, new Rectangle(-25, -21, 55, 50), 15,
                    Color.FromArgb(34, 107, 76, 174), Color.Empty);
                SwitcherAppearance.PaintRounded(canvas, new Rectangle(-28, -26, 55, 50), 15, fill, Color.Empty);
                SwitcherAppearance.DrawSymbol(canvas, symbol, new Rectangle(-12, -12, 24, 24), ink, false);
                canvas.Restore(state);
            }
        }
    }
}

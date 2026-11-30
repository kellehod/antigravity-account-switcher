using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AntigravityAccountSwitcherPortable
{
    internal sealed class TrayPopup : RoundedWindow
    {
        private const int PanelWidth = 352;
        private const int HeaderHeight = 82;
        private const int ProfileHeight = 52;
        private const int FooterHeight = 68;
        private const int MaxVisibleProfiles = 4;
        private readonly Timer entrance = new Timer { Interval = 15 };
        private readonly Stopwatch clock = new Stopwatch();
        private readonly ToolTip tips = new ToolTip();
        private readonly FlowLayoutPanel profiles;
        private readonly Button manage;
        private readonly Button quit;
        private readonly Bitmap brand;
        private readonly Action<string> switchAccount;
        private readonly Action addAccount;
        private Point target;
        private int rise;

        internal TrayPopup(Action<string> switchAccount, Action addAccount, Action manageAccounts, Action exit)
        {
            this.switchAccount = switchAccount;
            this.addAccount = addAccount;
            Text = TrayText.Get("Antigravity quick switch", "التبديل السريع في Antigravity", "Antigravity 快速切换");
            AccessibleName = Text;
            Font = SwitcherAppearance.LabelFont(10, false);
            BackColor = SwitcherAppearance.Surface;
            ForeColor = SwitcherAppearance.Foreground;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            ClientSize = new Size(PanelWidth, HeaderHeight + ProfileHeight + FooterHeight);

            brand = SwitcherAppearance.CreateGlyph(Pixels(38));
            var mark = new PictureBox
            {
                Image = brand, SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(18, 18, 38, 38)
            };
            var title = SwitcherAppearance.MakeLabel(TrayText.Get("Quick switch", "تبديل سريع", "快速切换"),
                new Rectangle(67, 14, 248, 29), 16, SwitcherAppearance.Foreground, true);
            var subtitle = SwitcherAppearance.MakeLabel("Antigravity",
                new Rectangle(68, 43, 254, 20), 9, SwitcherAppearance.Secondary, false);

            profiles = new FlowLayoutPanel
            {
                Location = new Point(16, HeaderHeight), Width = PanelWidth - 32,
                FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true,
                BackColor = SwitcherAppearance.Surface, TabIndex = 0, TabStop = false,
                AccessibleName = Localization.TranslateText("الحسابات المحفوظة")
            };
            manage = new SoftButton(TrayText.Get("Manage accounts", "إدارة الحسابات", "管理账号"), ButtonTone.Quiet, Symbol.Settings)
            {
                Bounds = new Rectangle(16, 0, 174, 42), TabIndex = 1
            };
            quit = new SoftButton(TrayText.Get("Quit", "إغلاق", "退出"), ButtonTone.Quiet, Symbol.Exit)
            {
                Bounds = new Rectangle(214, 0, 121, 42), TabIndex = 2
            };
            manage.Click += delegate { InvokeAfterDismiss(manageAccounts); };
            quit.Click += delegate { InvokeAfterDismiss(exit); };
            EntranceTimerSetup();
            Controls.AddRange(new Control[] { mark, title, subtitle, profiles, manage, quit });
            Localization.Apply(this);
            ApplyInitialScale();
        }

        internal void SetAccounts(IList<string> accounts, int visibleProfiles = MaxVisibleProfiles)
        {
            profiles.SuspendLayout();
            while (profiles.Controls.Count > 0)
            {
                tips.SetToolTip(profiles.Controls[0], null);
                profiles.Controls[0].Dispose();
            }
            bool scrolls = accounts.Count > visibleProfiles;
            int width = profiles.Width - (scrolls ? SystemInformation.VerticalScrollBarWidth : 0);
            foreach (string account in accounts)
            {
                string profile = account;
                var button = MakeProfileButton(profile, ButtonTone.Profile, Symbol.None, width);
                button.ProfileName = profile;
                if (TextRenderer.MeasureText(profile, button.Font).Width > width - Pixels(92))
                {
                    tips.SetToolTip(button, profile);
                }
                button.Click += delegate { InvokeAfterDismiss(delegate { switchAccount(profile); }); };
            }
            if (accounts.Count == 0)
            {
                var add = MakeProfileButton(TrayText.Get("Add an account", "إضافة حساب", "添加账号"),
                    ButtonTone.Outline, Symbol.Add, width);
                add.Click += delegate { InvokeAfterDismiss(addAccount); };
            }
            profiles.ResumeLayout();

            profiles.Height = Pixels(ProfileHeight) * Math.Min(Math.Max(1, accounts.Count), visibleProfiles);
            profiles.AutoScrollPosition = Point.Empty;
            int bottom = profiles.Bottom;
            manage.Top = quit.Top = bottom + Pixels(13);
            ClientSize = new Size(Pixels(PanelWidth), bottom + Pixels(FooterHeight));
            ActiveControl = null;
            Invalidate();
        }

        private SoftButton MakeProfileButton(string text, ButtonTone tone, Symbol symbol, int width)
        {
            var button = new SoftButton(text, tone, symbol)
            {
                Size = new Size(width, Pixels(ProfileHeight - 5)), Margin = new Padding(0, 0, 0, Pixels(5)),
                TabIndex = profiles.Controls.Count
            };
            profiles.Controls.Add(button);
            return button;
        }

        internal void Open(IList<string> accounts, Point anchor)
        {
            Rectangle workArea = Screen.FromPoint(anchor).WorkingArea;
            int room = workArea.Height - Pixels(HeaderHeight + FooterHeight + 18);
            int visibleProfiles = Math.Max(1, Math.Min(MaxVisibleProfiles, room / Pixels(ProfileHeight)));
            SetAccounts(accounts, visibleProfiles);
            target = PopupLocation(workArea, anchor, Size, Pixels(9));
            rise = anchor.Y >= target.Y ? Math.Min(Pixels(11), workArea.Bottom - (target.Y + Height))
                : -Math.Min(Pixels(11), target.Y - workArea.Top);
            bool animate = SystemInformation.IsMenuAnimationEnabled && !SystemInformation.HighContrast && ClientMotionEnabled();
            Location = animate ? new Point(target.X, target.Y + rise) : target;
            Opacity = animate ? .65 : 1;
            Show();
            Activate();
            if (animate)
            {
                clock.Restart();
                entrance.Start();
            }
        }

        internal static Point PopupLocation(Rectangle area, Point anchor, Size panel, int gap)
        {
            int x = anchor.X - panel.Width / 2;
            int y = anchor.Y - panel.Height - gap;
            if (anchor.X < area.Left)
            {
                x = area.Left + gap;
                y = anchor.Y - panel.Height / 2;
            }
            else if (anchor.X >= area.Right)
            {
                x = area.Right - panel.Width - gap;
                y = anchor.Y - panel.Height / 2;
            }
            else if (y < area.Top + gap)
            {
                y = anchor.Y + gap;
            }
            x = Math.Max(area.Left + gap, Math.Min(x, area.Right - panel.Width - gap));
            y = Math.Max(area.Top + gap, Math.Min(y, area.Bottom - panel.Height - gap));
            return new Point(x, y);
        }

        private void EntranceTimerSetup()
        {
            entrance.Tick += delegate
            {
                double progress = Math.Min(clock.Elapsed.TotalMilliseconds / 210, 1);
                double remaining = 1 - progress;
                double easing = 1 + 2.05 * remaining * remaining * remaining - 3.05 * remaining * remaining;
                Location = new Point(target.X, target.Y + (int)Math.Round(rise * (1 - easing)));
                Opacity = Math.Min(1, .65 + progress * 1.1);
                if (progress >= 1)
                {
                    entrance.Stop();
                }
            };
        }

        private void InvokeAfterDismiss(Action action)
        {
            Hide();
            action();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            Hide();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible)
            {
                entrance.Stop();
                Opacity = 1;
            }
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Hide();
                return true;
            }
            if (keyData == Keys.Up || keyData == Keys.Down)
            {
                SelectNextControl(ActiveControl, keyData == Keys.Down, true, true, true);
                return true;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int y = profiles.Bottom + Pixels(5);
            using (var pen = new Pen(SwitcherAppearance.Line))
            {
                e.Graphics.DrawLine(pen, Pixels(18), y, Width - Pixels(18), y);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                entrance.Dispose();
                tips.Dispose();
                brand.Dispose();
            }
            base.Dispose(disposing);
        }

        private static bool ClientMotionEnabled()
        {
            const uint GetClientAreaAnimation = 0x1042;
            bool enabled;
            return SystemParametersInfo(GetClientAreaAnimation, 0, out enabled, 0) && enabled;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint action, uint parameter, [MarshalAs(UnmanagedType.Bool)] out bool value, uint flags);
    }
}

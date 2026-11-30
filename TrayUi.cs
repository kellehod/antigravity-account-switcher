using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace AntigravityAccountSwitcherPortable
{
    internal sealed class TrayApplication : ApplicationContext
    {
        private readonly NotifyIcon trayIcon;
        private readonly ContextMenuStrip menu;
        private readonly Icon icon;
        private readonly System.Windows.Forms.Timer reopenTimer;
        private MainForm window;

        public static void Run(string[] args)
        {
            const string name = @"Local\AntigravityAccountSwitcher.Tray";
            bool firstInstance;
            using (var opener = new EventWaitHandle(false, EventResetMode.AutoReset, name + ".Open"))
            using (var instance = new Mutex(false, name, out firstInstance))
            {
                bool trayOnly = args.Length == 1 && args[0] == "--tray";
                if (!firstInstance)
                {
                    if (!trayOnly)
                    {
                        opener.Set();
                    }
                    return;
                }

                using (var context = new TrayApplication(opener))
                {
                    if (!trayOnly)
                    {
                        context.ShowManager();
                    }
                    Application.Run(context);
                }
            }
        }

        private TrayApplication(EventWaitHandle opener)
        {
            icon = SwitcherAppearance.CreateIcon();
            menu = SwitcherAppearance.CreateMenu();
            menu.Opening += delegate(object sender, System.ComponentModel.CancelEventArgs e)
            {
                if (window != null && window.AccountActionInProgress)
                {
                    e.Cancel = true;
                    return;
                }
                try
                {
                    PopulateMenu(CredentialVault.ListAccounts());
                    e.Cancel = false;
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                    e.Cancel = true;
                }
            };

            trayIcon = new NotifyIcon
            {
                Text = "Antigravity Account Switcher",
                Icon = icon,
                ContextMenuStrip = menu,
                Visible = true
            };
            trayIcon.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                {
                    menu.Show(Cursor.Position);
                }
            };

            reopenTimer = new System.Windows.Forms.Timer { Interval = 250 };
            reopenTimer.Tick += delegate
            {
                if (opener.WaitOne(0))
                {
                    ShowManager();
                }
            };
            reopenTimer.Start();
        }

        private void PopulateMenu(IList<string> accounts)
        {
            SwitcherAppearance.ClearMenu(menu);
            menu.RightToLeft = Localization.IsArabic ? RightToLeft.Yes : RightToLeft.No;
            var heading = menu.Items.Add(TrayText.Get("Switch account", "تبديل الحساب", "切换账号"));
            heading.Enabled = false;

            if (accounts.Count == 0)
            {
                menu.Items.Add(TrayText.Get("Add an account…", "إضافة حساب…", "添加账号…"), null, delegate
                {
                    if (ShowManager())
                    {
                        window.AddAccount();
                    }
                });
            }
            foreach (string account in accounts)
            {
                string profile = account;
                menu.Items.Add(profile, null, delegate
                {
                    MainForm manager = GetManager();
                    manager.LaunchAccount(profile, manager.Visible ? manager : null);
                });
            }
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(TrayText.Get("Manage accounts…", "إدارة الحسابات…", "管理账号…"), null, delegate { ShowManager(); });
            menu.Items.Add(TrayText.Get("Quit switcher", "إغلاق المبدّل", "退出切换器"), null, delegate { ExitThread(); });
        }

        private MainForm GetManager()
        {
            if (window == null)
            {
                window = new MainForm(icon, ChangeLanguage);
                window.FormClosing += delegate(object sender, FormClosingEventArgs e)
                {
                    if (e.CloseReason == CloseReason.UserClosing)
                    {
                        e.Cancel = true;
                        window.Hide();
                    }
                    else
                    {
                        ExitThread();
                    }
                };
            }
            return window;
        }

        private bool ShowManager()
        {
            try
            {
                MainForm manager = GetManager();
                if (manager.AccountActionInProgress)
                {
                    return false;
                }
                manager.RefreshAccounts();
                manager.Show();
                manager.WindowState = FormWindowState.Normal;
                manager.Activate();
                return true;
            }
            catch (Exception ex)
            {
                ShowError(ex);
                return false;
            }
        }

        private void ChangeLanguage(string language)
        {
            try
            {
                Localization.SetLanguage(language);
                MainForm previous = window;
                window = null;
                previous.Dispose();
                ShowManager();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void ShowError(Exception ex)
        {
            LocalizedMessageBox.Show(null, ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                reopenTimer.Dispose();
                trayIcon.Visible = false;
                trayIcon.Dispose();
                menu.Dispose();
                if (window != null)
                {
                    window.Dispose();
                }
                icon.Dispose();
            }
            base.Dispose(disposing);
        }
    }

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
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(544, 420);
            BackColor = SwitcherAppearance.Background;
            ForeColor = SwitcherAppearance.Foreground;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;

            brand = SwitcherAppearance.CreateGlyph(48);
            var mark = new PictureBox { Image = brand, Bounds = new Rectangle(24, 25, 48, 48) };
            var title = new Label
            {
                Text = TrayText.Get("Accounts", "الحسابات", "账号管理"),
                Bounds = new Rectangle(88, 24, 335, 31),
                Font = new Font("Segoe UI Semibold", 19F),
                AutoEllipsis = true
            };
            var subtitle = new Label
            {
                Text = TrayText.Get("Antigravity Account Switcher", "مبدّل حسابات Antigravity", "Antigravity 账号切换器"),
                Bounds = new Rectangle(89, 56, 335, 22),
                ForeColor = SwitcherAppearance.Secondary,
                AutoEllipsis = true
            };

            var more = SwitcherAppearance.MakeButton("⋯", new Rectangle(476, 29, 44, 40), false);
            more.AccessibleName = TrayText.Get("More options", "خيارات إضافية", "更多选项");
            more.Font = new Font("Segoe UI", 17F);
            actions = SwitcherAppearance.CreateMenu();
            shortcutItem = new ToolStripMenuItem(Localization.TranslateText("إنشاء اختصار للحساب"), null, delegate { CreateSelectedShortcut(); });
            deleteItem = new ToolStripMenuItem(Localization.TranslateText("حذف الحساب المحفوظ"), null, delegate { DeleteSelectedAccount(); });
            installItem = new ToolStripMenuItem("", null, delegate { InstallLocally(); });
            var language = new ToolStripMenuItem(TrayText.Get("Language", "اللغة", "语言"));
            AddLanguage(language, "简体中文", "zh", changeLanguage);
            AddLanguage(language, "English", "en", changeLanguage);
            AddLanguage(language, "العربية", "ar", changeLanguage);

            actions.Items.AddRange(new ToolStripItem[]
            {
                shortcutItem,
                deleteItem,
                new ToolStripSeparator(),
                language,
                new ToolStripMenuItem(Localization.TranslateText("تحديث القائمة"), null, delegate { RefreshAccounts(); }),
                new ToolStripMenuItem(Localization.TranslateText("طريقة الاستخدام"), null, delegate { ShowHelp(); }),
                installItem
            });
            actions.RightToLeft = Localization.IsArabic ? RightToLeft.Yes : RightToLeft.No;
            more.Click += delegate { actions.Show(more, 0, more.Height); };

            var heading = new Label
            {
                Text = Localization.TranslateText("الحسابات المحفوظة"),
                Bounds = new Rectangle(24, 103, 230, 23),
                Font = new Font("Segoe UI Semibold", 10F)
            };
            var accountPanel = new Panel
            {
                Bounds = new Rectangle(24, 132, 496, 181),
                BackColor = SwitcherAppearance.Surface,
                Padding = new Padding(8)
            };
            accountsList = new ListBox
            {
                Dock = DockStyle.Fill,
                AccessibleName = heading.Text,
                BackColor = SwitcherAppearance.Surface,
                ForeColor = SwitcherAppearance.Foreground,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                IntegralHeight = false,
                ItemHeight = 40
            };
            accountsList.DrawItem += DrawAccount;
            emptyState = new Label
            {
                Text = TrayText.Get("Your saved accounts will appear here.", "تظهر حساباتك المحفوظة هنا.", "添加后，账号会显示在这里。"),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = SwitcherAppearance.Secondary
            };
            accountPanel.Controls.Add(accountsList);
            accountPanel.Controls.Add(emptyState);
            emptyState.BringToFront();

            var add = SwitcherAppearance.MakeButton(TrayText.Get("Add account", "إضافة حساب", "添加账号"),
                new Rectangle(24, 331, 240, 40), false);
            launchButton = SwitcherAppearance.MakeButton(TrayText.Get("Switch to account", "تبديل الحساب", "切换到所选账号"),
                new Rectangle(280, 331, 240, 40), true);
            launchButton.Click += delegate { LaunchSelectedAccount(); };
            add.Click += delegate { AddAccount(); };
            accountsList.DoubleClick += delegate
            {
                if (accountsList.IndexFromPoint(accountsList.PointToClient(Cursor.Position)) >= 0)
                {
                    LaunchSelectedAccount();
                }
            };
            accountsList.SelectedIndexChanged += delegate { UpdateButtons(); };

            statusLabel = new LocalizedLabel
            {
                Bounds = new Rectangle(24, 385, 496, 24),
                AutoEllipsis = true,
                ForeColor = SwitcherAppearance.Secondary
            };
            Controls.AddRange(new Control[] { mark, title, subtitle, more, heading, accountPanel, add, launchButton, statusLabel });
            Localization.Apply(this);
            AcceptButton = launchButton;
            UpdateInstallationStatus();
            SetAccounts(new string[0]);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            accountsList.ItemHeight = (int)Math.Ceiling(40 * CreateGraphicsDpiScale());
        }

        private float CreateGraphicsDpiScale()
        {
            using (Graphics graphics = CreateGraphics())
            {
                return graphics.DpiY / 96F;
            }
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

            bool selected = (e.State & DrawItemState.Selected) != 0;
            Rectangle row = Rectangle.Inflate(e.Bounds, -2, -2);
            using (var back = new SolidBrush(SwitcherAppearance.Surface))
            using (var foreground = new SolidBrush(SwitcherAppearance.Foreground))
            using (var accent = new SolidBrush(SwitcherAppearance.Selection))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
                if (selected)
                {
                    using (GraphicsPath shape = SwitcherAppearance.Rounded(row, 7))
                    {
                        e.Graphics.FillPath(accent, shape);
                    }
                }
                string account = (string)accountsList.Items[e.Index];
                int separator = account.LastIndexOf('-');
                string initial = account.Substring(separator >= 0 && separator < account.Length - 1 ? separator + 1 : 0, 1);
                int badgeSize = row.Height - 12;
                int badgeX = Localization.IsArabic ? row.Right - badgeSize - 9 : row.Left + 9;
                int badgeY = row.Top + 6;
                using (GraphicsPath badge = SwitcherAppearance.Rounded(new Rectangle(badgeX, badgeY, badgeSize, badgeSize), 6))
                {
                    e.Graphics.FillPath(selected ? back : accent, badge);
                }
                TextRenderer.DrawText(e.Graphics, initial.ToUpperInvariant(), accountsList.Font,
                    new Rectangle(badgeX, badgeY, badgeSize, badgeSize), foreground.Color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                Rectangle name = Rectangle.Inflate(row, -9, 0);
                if (!Localization.IsArabic)
                {
                    name.X += badgeSize + 10;
                }
                name.Width -= badgeSize + 10;
                TextRenderer.DrawText(e.Graphics, account, accountsList.Font, name, foreground.Color,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                    (Localization.IsArabic ? TextFormatFlags.Right : TextFormatFlags.Left));
            }
            e.DrawFocusRectangle();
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
    }

    internal static class SwitcherAppearance
    {
        internal static readonly Color Background = Color.FromArgb(20, 24, 36);
        internal static readonly Color Surface = Color.FromArgb(29, 35, 51);
        internal static readonly Color Foreground = Color.FromArgb(241, 244, 252);
        internal static readonly Color Secondary = Color.FromArgb(168, 181, 207);
        internal static readonly Color Selection = Color.FromArgb(51, 65, 105);
        private static readonly Color Accent = Color.FromArgb(87, 100, 212);

        internal static Button MakeButton(string text, Rectangle bounds, bool primary)
        {
            var button = new Button
            {
                Text = text,
                Bounds = bounds,
                BackColor = primary ? Accent : Surface,
                ForeColor = Foreground,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Selection;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(106, 119, 238) : Selection;
            button.FlatAppearance.MouseDownBackColor = primary ? Color.FromArgb(73, 85, 181) : Background;
            return button;
        }

        internal static ContextMenuStrip CreateMenu()
        {
            return new ContextMenuStrip
            {
                BackColor = Surface,
                ForeColor = Foreground,
                Renderer = new ToolStripProfessionalRenderer(new MenuColors()),
                ShowImageMargin = false,
                Padding = new Padding(5)
            };
        }

        internal static void ClearMenu(ContextMenuStrip menu)
        {
            while (menu.Items.Count > 0)
            {
                ToolStripItem item = menu.Items[0];
                menu.Items.RemoveAt(0);
                item.Dispose();
            }
        }

        private sealed class MenuColors : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Surface; } }
            public override Color MenuBorder { get { return Selection; } }
            public override Color MenuItemBorder { get { return Selection; } }
            public override Color MenuItemSelected { get { return Selection; } }
            public override Color MenuItemSelectedGradientBegin { get { return Selection; } }
            public override Color MenuItemSelectedGradientEnd { get { return Selection; } }
            public override Color MenuItemPressedGradientBegin { get { return Selection; } }
            public override Color MenuItemPressedGradientEnd { get { return Selection; } }
            public override Color SeparatorDark { get { return Selection; } }
            public override Color SeparatorLight { get { return Surface; } }
        }

        internal static GraphicsPath Rounded(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static Bitmap CreateGlyph(int size)
        {
            var bitmap = new Bitmap(size, size);
            using (Graphics canvas = Graphics.FromImage(bitmap))
            using (GraphicsPath shape = Rounded(new Rectangle(0, 0, size, size), size / 4))
            using (var background = new LinearGradientBrush(new Rectangle(0, 0, size, size), Color.FromArgb(111, 105, 238), Color.FromArgb(63, 74, 182), 66F))
            using (var line = new Pen(Foreground, 2.7F))
            using (var dot = new SolidBrush(Color.FromArgb(104, 240, 212)))
            {
                canvas.SmoothingMode = SmoothingMode.AntiAlias;
                canvas.FillPath(background, shape);
                canvas.ScaleTransform(size / 48F, size / 48F);
                line.StartCap = LineCap.Round;
                line.EndCap = LineCap.Round;
                canvas.DrawLines(line, new PointF[] { new PointF(11, 19), new PointF(32, 19), new PointF(26, 13) });
                canvas.DrawLines(line, new PointF[] { new PointF(37, 29), new PointF(16, 29), new PointF(22, 35) });
                canvas.FillEllipse(dot, 33F, 10F, 6F, 6F);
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
                    using (Icon borrowed = Icon.FromHandle(handle))
                    {
                        return (Icon)borrowed.Clone();
                    }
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

    internal static class TrayText
    {
        internal static string Get(string english, string arabic, string chinese)
        {
            switch (Localization.Language)
            {
                case "ar": return arabic;
                case "zh": return chinese;
                default: return english;
            }
        }

        internal static string Help()
        {
            return Get(
                "Add each account once and sign in inside Antigravity. Select a saved account from the notification area to switch. Closing this window keeps the switcher in the notification area.",
                "أضف كل حساب مرة واحدة وسجّل الدخول داخل Antigravity. اختر حسابًا محفوظًا من منطقة الإعلام للتبديل. إغلاق هذه النافذة يبقي المبدّل في منطقة الإعلام.",
                "每个账号添加一次，在 Antigravity 中完成登录。以后点任务栏通知区域的图标，就能选择已保存的账号。关闭管理窗口后，切换器会留在托盘里。");
        }
    }

    internal static class ChineseText
    {
        private static readonly string[,] Phrases =
        {
            { "All Antigravity windows must be closed before switching accounts.", "切换账号前需要关闭 Antigravity 窗口。" },
            { "Save your work, wait for running tasks to finish, then select Yes.", "请保存文件并等任务结束，再确认切换。" },
            { "Do you want to delete the saved account \"", "从切换器移除账号 \"" },
            { "\" from the switcher?", "\"？" },
            { "Project and conversation files will not be deleted.", "项目和对话文件会保留。" },
            { "After the correct email appears on the account page, return to this message and select OK.", "确认账号页面显示正确邮箱，然后回到这里点击「确定」。" },
            { "Sign-in is not complete. Finish signing in, then select OK again.", "登录尚未完成。完成登录后，再点击「确定」。" },
            { "Sign in with the new account in Antigravity now.", "请在 Antigravity 中登录要添加的账号。" },
            { "Select Cancel to restore the previous account.", "点击「取消」可以恢复原账号。" },
            { "The app was installed locally and a desktop shortcut was created.", "已完成本地安装并创建桌面快捷方式。" },
            { "The account was saved and its desktop shortcut was created.", "账号已保存，桌面快捷方式已创建。" },
            { "No accounts are saved. Select Add New Account to begin.", "点击「添加账号」开始。" },
            { "Enter a short name using English letters, numbers, or hyphens only:", "输入一个简短名称，可用英文字母、数字和连字符。" },
            { "Invalid name. Use English letters, numbers, or hyphens without spaces.", "名称无效。请使用英文字母、数字或连字符。" },
            { "An account with this name is already saved. Choose another name.", "该名称已被使用，请选其他名称。" },
            { "Could not launch the account:", "无法启动账号。" },
            { "Could not add the account:", "无法添加账号。" },
            { "Could not create the shortcut:", "无法创建快捷方式。" },
            { "Could not delete the account:", "无法移除账号。" },
            { "Could not install the app:", "无法安装应用。" },
            { "Installation completed successfully.\r\n\r\nLocation:", "安装完成。\r\n\r\n安装位置" },
            { "Account setup was canceled and the previous account was restored.", "已取消添加，原账号已恢复。" },
            { "Antigravity was not found. Install it first, then try again.", "找不到 Antigravity，请先安装。" },
            { "Create Account Shortcut", "创建账号快捷方式" },
            { "Delete Saved Account", "移除所选账号" },
            { "Install on This Computer", "安装到本机默认位置" },
            { "Update Installed Version", "更新默认位置的安装" },
            { "Saved Accounts", "已保存的账号" },
            { "Refresh List", "刷新列表" },
            { "How to Use", "使用说明" },
            { "New Account Name", "新账号名称" },
            { "Sign In New Account", "登录新账号" },
            { "Confirm App Closure", "确认关闭 Antigravity" },
            { "Confirm Deletion", "确认移除" },
            { "Account Added", "已添加账号" },
            { "Installation Complete", "安装完成" },
            { "Sign-in Incomplete", "登录未完成" },
            { "Invalid Name", "名称无效" },
            { "Name Already Used", "名称已使用" },
            { "Launched account:", "已启动账号" },
            { "Shortcut created:", "已创建快捷方式" },
            { "Switch canceled.", "已取消切换。" },
            { "Could not verify that the account was saved.", "无法验证账号已保存。" },
            { "The requested account is not saved on this device.", "该账号尚未保存到此设备。" },
            { "Could not close the app completely.", "无法完全关闭应用。" },
            { "Could not access the Windows shortcut service.", "无法访问 Windows 快捷方式服务。" },
            { "Could not read the account credentials.", "无法读取账号凭据。" },
            { "Could not save the account credentials.", "无法保存账号凭据。" },
            { "The account name is invalid.", "账号名称无效。" },
            { "An account with this name is already saved.", "该名称已被使用。" },
            { "Example: account3 or work-account", "例如 Pro-A 或 work-account" }
        };

        internal static string Translate(string text)
        {
            for (int index = 0; index < Phrases.GetLength(0); index++)
            {
                text = text.Replace(Phrases[index, 0], Phrases[index, 1]);
            }
            switch (text)
            {
                case "OK": return "确定";
                case "Cancel": return "取消";
                case "Error": return "错误";
                default: return text;
            }
        }
    }
}

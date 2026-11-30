using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace AntigravityAccountSwitcherPortable
{
    internal sealed class TrayApplication : ApplicationContext
    {
        private readonly NotifyIcon trayIcon;
        private readonly Icon icon;
        private readonly System.Windows.Forms.Timer reopenTimer;
        private MainForm window;
        private TrayPopup popup;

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
            trayIcon = new NotifyIcon
            {
                Text = "Antigravity Account Switcher",
                Icon = icon,
                Visible = true
            };
            trayIcon.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
                {
                    ToggleTrayPopup();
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

        private void ToggleTrayPopup()
        {
            if (window != null && window.AccountActionInProgress)
            {
                return;
            }
            try
            {
                if (popup == null)
                {
                    popup = new TrayPopup(SwitchFromTray, AddFromTray, delegate { ShowManager(); }, ExitThread);
                }
                if (popup.Visible)
                {
                    popup.Hide();
                }
                else
                {
                    popup.Open(CredentialVault.ListAccounts(), Cursor.Position);
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void SwitchFromTray(string profile)
        {
            MainForm manager = GetManager();
            manager.LaunchAccount(profile, manager.Visible ? manager : null);
        }

        private void AddFromTray()
        {
            if (ShowManager())
            {
                window.AddAccount();
            }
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
                if (popup != null)
                {
                    popup.Dispose();
                    popup = null;
                }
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
                if (popup != null)
                {
                    popup.Dispose();
                }
                if (window != null)
                {
                    window.Dispose();
                }
                icon.Dispose();
            }
            base.Dispose(disposing);
        }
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

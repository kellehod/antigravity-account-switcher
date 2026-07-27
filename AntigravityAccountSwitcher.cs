using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;

[assembly: AssemblyTitle("Antigravity Account Switcher")]
[assembly: AssemblyDescription("Local account switcher for the Antigravity Windows app")]
[assembly: AssemblyCompany("Local Utility")]
[assembly: AssemblyProduct("Antigravity Account Switcher")]
[assembly: AssemblyVersion("1.1.1.0")]
[assembly: AssemblyFileVersion("1.1.1.0")]

namespace AntigravityAccountSwitcherPortable
{
    internal static class Localization
    {
        private static readonly KeyValuePair<string, string>[] Translations =
        {
            new KeyValuePair<string, string>("الحسابات لا تنتقل داخل الفلاشة؛ يجب تسجيلها مرة واحدة على كل جهاز لأن ويندوز يحمي بيانات الاعتماد لكل جهاز ومستخدم.", "Accounts are not carried on the flash drive. Add them once on each computer because Windows protects credentials per device and user."),
            new KeyValuePair<string, string>("يجب إغلاق جميع نوافذ Antigravity قبل تبديل الحساب.\r\n\r\nاحفظ أي عمل جارٍ وانتظر انتهاء المهام، ثم اضغط نعم.", "All Antigravity windows must be closed before switching accounts.\r\n\r\nSave your work, wait for running tasks to finish, then select Yes."),
            new KeyValuePair<string, string>("هل تريد حذف الحساب المحفوظ «", "Do you want to delete the saved account \""),
            new KeyValuePair<string, string>("» من المبدّل؟\r\n\r\nلن تُحذف ملفات المشاريع أو المحادثات.", "\" from the switcher?\r\n\r\nProject and conversation files will not be deleted."),
            new KeyValuePair<string, string>("أضف حساباتك مرة واحدة، ثم بدّل بينها دون تسجيل خروج ودخول يدوي.", "Add your accounts once, then switch between them without repeated sign-out and sign-in."),
            new KeyValuePair<string, string>("بعد ظهور البريد الصحيح في صفحة الحساب، ارجع إلى هذه الرسالة واضغط موافق.", "After the correct email appears on the account page, return to this message and select OK."),
            new KeyValuePair<string, string>("لم يكتمل تسجيل الدخول بعد. أكمل التسجيل ثم اضغط موافق مرة أخرى.", "Sign-in is not complete. Finish signing in, then select OK again."),
            new KeyValuePair<string, string>("سجّل الدخول الآن بالحساب الجديد داخل Antigravity.", "Sign in with the new account in Antigravity now."),
            new KeyValuePair<string, string>("اضغط إلغاء للتراجع وإعادة الحساب السابق.", "Select Cancel to restore the previous account."),
            new KeyValuePair<string, string>("تم تثبيت البرنامج محليًا وإنشاء اختصاره على سطح المكتب.", "The app was installed locally and a desktop shortcut was created."),
            new KeyValuePair<string, string>("تم حفظ الحساب وإنشاء اختصاره على سطح المكتب.", "The account was saved and its desktop shortcut was created."),
            new KeyValuePair<string, string>("لا توجد حسابات محفوظة. اضغط «إضافة حساب جديد» للبدء.", "No accounts are saved. Select Add New Account to begin."),
            new KeyValuePair<string, string>("اكتب اسمًا مختصرًا بحروف إنجليزية أو أرقام أو شرطة فقط:", "Enter a short name using English letters, numbers, or hyphens only:"),
            new KeyValuePair<string, string>("الاسم غير صالح. استخدم حروفًا إنجليزية أو أرقامًا أو شرطة، دون مسافات.", "Invalid name. Use English letters, numbers, or hyphens without spaces."),
            new KeyValuePair<string, string>("يوجد حساب محفوظ بهذا الاسم. اختر اسمًا مختلفًا.", "An account with this name is already saved. Choose another name."),
            new KeyValuePair<string, string>("تعذر تشغيل الحساب:", "Could not launch the account:"),
            new KeyValuePair<string, string>("تعذرت إضافة الحساب:", "Could not add the account:"),
            new KeyValuePair<string, string>("تعذر إنشاء الاختصار:", "Could not create the shortcut:"),
            new KeyValuePair<string, string>("تعذر حذف الحساب:", "Could not delete the account:"),
            new KeyValuePair<string, string>("تعذر تثبيت البرنامج:", "Could not install the app:"),
            new KeyValuePair<string, string>("تم التثبيت بنجاح.\r\n\r\nالموقع:", "Installation completed successfully.\r\n\r\nLocation:"),
            new KeyValuePair<string, string>("أُلغيت إضافة الحساب وأُعيد الحساب السابق.", "Account setup was canceled and the previous account was restored."),
            new KeyValuePair<string, string>("لم يتم العثور على Antigravity. ثبّت البرنامج أولًا ثم حاول مرة أخرى.", "Antigravity was not found. Install it first, then try again."),
            new KeyValuePair<string, string>("إدارة حسابات Antigravity", "Manage Antigravity Accounts"),
            new KeyValuePair<string, string>("مبدّل حسابات Antigravity", "Antigravity Account Switcher"),
            new KeyValuePair<string, string>("تشغيل الحساب المحدد", "Launch Selected Account"),
            new KeyValuePair<string, string>("إضافة حساب جديد", "Add New Account"),
            new KeyValuePair<string, string>("إنشاء اختصار للحساب", "Create Account Shortcut"),
            new KeyValuePair<string, string>("حذف الحساب المحفوظ", "Delete Saved Account"),
            new KeyValuePair<string, string>("تثبيت على هذا الكمبيوتر", "Install on This Computer"),
            new KeyValuePair<string, string>("تحديث النسخة المثبتة", "Update Installed Version"),
            new KeyValuePair<string, string>("الحسابات المحفوظة", "Saved Accounts"),
            new KeyValuePair<string, string>("تحديث القائمة", "Refresh List"),
            new KeyValuePair<string, string>("طريقة الاستخدام", "How to Use"),
            new KeyValuePair<string, string>("اسم الحساب الجديد", "New Account Name"),
            new KeyValuePair<string, string>("تسجيل الحساب الجديد", "Sign In New Account"),
            new KeyValuePair<string, string>("تأكيد إغلاق البرنامج", "Confirm App Closure"),
            new KeyValuePair<string, string>("تأكيد الحذف", "Confirm Deletion"),
            new KeyValuePair<string, string>("اكتملت الإضافة", "Account Added"),
            new KeyValuePair<string, string>("اكتمل التثبيت", "Installation Complete"),
            new KeyValuePair<string, string>("لم يكتمل التسجيل", "Sign-in Incomplete"),
            new KeyValuePair<string, string>("اسم غير صالح", "Invalid Name"),
            new KeyValuePair<string, string>("الاسم مستخدم", "Name Already Used"),
            new KeyValuePair<string, string>("عدد الحسابات المحفوظة:", "Saved accounts:"),
            new KeyValuePair<string, string>("تم تشغيل الحساب:", "Launched account:"),
            new KeyValuePair<string, string>("تم إنشاء الاختصار:", "Shortcut created:"),
            new KeyValuePair<string, string>("أُلغي التبديل.", "Switch canceled."),
            new KeyValuePair<string, string>("تعذر التحقق من حفظ الحساب.", "Could not verify that the account was saved."),
            new KeyValuePair<string, string>("الحساب المطلوب غير محفوظ على هذا الجهاز.", "The requested account is not saved on this device."),
            new KeyValuePair<string, string>("تعذر إغلاق البرنامج بالكامل.", "Could not close the app completely."),
            new KeyValuePair<string, string>("تعذر الوصول إلى خدمة اختصارات ويندوز.", "Could not access the Windows shortcut service."),
            new KeyValuePair<string, string>("تعذرت قراءة بيانات اعتماد الحساب.", "Could not read the account credentials."),
            new KeyValuePair<string, string>("تعذر حفظ بيانات اعتماد الحساب.", "Could not save the account credentials."),
            new KeyValuePair<string, string>("اسم الحساب غير صالح.", "The account name is invalid."),
            new KeyValuePair<string, string>("يوجد حساب محفوظ بهذا الاسم.", "An account with this name is already saved."),
            new KeyValuePair<string, string>("مثال: account3 أو work-account", "Example: account3 or work-account"),
            new KeyValuePair<string, string>("موافق", "OK"),
            new KeyValuePair<string, string>("إلغاء", "Cancel"),
            new KeyValuePair<string, string>("خطأ", "Error"),
            new KeyValuePair<string, string>("١. ثبّت البرنامج محليًا عند تشغيله من الفلاشة.", "1. Install the app locally when running it from a flash drive."),
            new KeyValuePair<string, string>("٢. اضغط «إضافة حساب جديد» واختر اسمًا مختصرًا.", "2. Select Add New Account and choose a short name."),
            new KeyValuePair<string, string>("٣. سجّل الدخول بالحساب داخل Antigravity.", "3. Sign in to the account in Antigravity."),
            new KeyValuePair<string, string>("٤. بعد ظهور البريد الصحيح، ارجع إلى رسالة المبدّل واضغط موافق.", "4. After the correct email appears, return to the switcher message and select OK."),
            new KeyValuePair<string, string>("٥. لتبديل الحساب لاحقًا، حدده واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره.", "5. To switch later, select the account and choose Launch Selected Account, or use its shortcut.")
        };

        public static bool IsArabic
        {
            get
            {
                try
                {
                    if (File.Exists(LanguagePath))
                    {
                        return !File.ReadAllText(LanguagePath).Trim()
                            .Equals("en", StringComparison.OrdinalIgnoreCase);
                    }
                }
                catch
                {
                }
                return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                    .Equals("ar", StringComparison.OrdinalIgnoreCase);
            }
        }

        private static string LanguagePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AntigravityAccountSwitcher",
                    "language.txt");
            }
        }

        public static string TranslateText(string text)
        {
            if (IsArabic || string.IsNullOrEmpty(text))
            {
                return text;
            }
            foreach (KeyValuePair<string, string> item in
                Translations.OrderByDescending(pair => pair.Key.Length))
            {
                text = text.Replace(item.Key, item.Value);
            }
            return text;
        }

        public static void Apply(Form form)
        {
            form.RightToLeft = IsArabic ? RightToLeft.Yes : RightToLeft.No;
            form.RightToLeftLayout = IsArabic;
            ApplyControls(form.Controls);
            form.Text = TranslateText(form.Text);
        }

        private static void ApplyControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                control.Text = TranslateText(control.Text);
                if (control.HasChildren)
                {
                    ApplyControls(control.Controls);
                }
            }
        }

        public static void Toggle()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LanguagePath));
            File.WriteAllText(LanguagePath, IsArabic ? "en" : "ar");
        }
    }

    internal sealed class LocalizedLabel : Label
    {
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = Localization.TranslateText(value); }
        }
    }

    internal sealed class LocalizedButton : Button
    {
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = Localization.TranslateText(value); }
        }
    }

    internal static class LocalizedMessageBox
    {
        public static DialogResult Show(
            string text,
            string caption,
            MessageBoxButtons buttons,
            MessageBoxIcon icon,
            MessageBoxDefaultButton defaultButton,
            MessageBoxOptions options)
        {
            return MessageBox.Show(
                Localization.TranslateText(text),
                Localization.TranslateText(caption),
                buttons,
                icon,
                defaultButton,
                Localization.IsArabic ? MessageBoxOptions.RtlReading : 0);
        }

        public static DialogResult Show(
            IWin32Window owner,
            string text,
            string caption,
            MessageBoxButtons buttons,
            MessageBoxIcon icon)
        {
            return MessageBox.Show(
                owner,
                Localization.TranslateText(text),
                Localization.TranslateText(caption),
                buttons,
                icon,
                MessageBoxDefaultButton.Button1,
                Localization.IsArabic ? MessageBoxOptions.RtlReading : 0);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length == 2 && args[0].Equals("--launch", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    AccountOperations.LaunchAccount(args[1], null);
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        "تعذر تشغيل الحساب:\r\n\r\n" + ex.Message,
                        "مبدّل حسابات Antigravity",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RtlReading);
                }
                return;
            }

            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        private readonly ListBox accountsList;
        private readonly LocalizedLabel statusLabel;
        private readonly Button launchButton;
        private readonly Button addButton;
        private readonly Button deleteButton;
        private readonly Button shortcutButton;
        private readonly Button installButton;
        private readonly Button refreshButton;
        private readonly Button helpButton;

        public MainForm()
        {
            Text = "مبدّل حسابات Antigravity";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(660, 520);
            Size = new Size(760, 590);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(246, 248, 252);

            var title = new Label
            {
                Text = "إدارة حسابات Antigravity",
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 24)
            };

            var subtitle = new Label
            {
                Text = "أضف حساباتك مرة واحدة، ثم بدّل بينها دون تسجيل خروج ودخول يدوي.",
                AutoSize = true,
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(33, 72)
            };

            var accountsLabel = new Label
            {
                Text = "الحسابات المحفوظة",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(33, 112)
            };

            accountsList = new ListBox
            {
                Location = new Point(32, 144),
                Size = new Size(432, 294),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                IntegralHeight = false,
                Font = new Font("Segoe UI", 11F)
            };
            accountsList.DoubleClick += delegate { LaunchSelectedAccount(); };
            accountsList.SelectedIndexChanged += delegate { UpdateButtons(); };

            launchButton = MakeButton("تشغيل الحساب المحدد", 490, 144, true);
            launchButton.Click += delegate { LaunchSelectedAccount(); };

            addButton = MakeButton("إضافة حساب جديد", 490, 194, false);
            addButton.Click += delegate { AddAccount(); };

            shortcutButton = MakeButton("إنشاء اختصار للحساب", 490, 244, false);
            shortcutButton.Click += delegate { CreateSelectedShortcut(); };

            deleteButton = MakeButton("حذف الحساب المحفوظ", 490, 294, false);
            deleteButton.Click += delegate { DeleteSelectedAccount(); };

            installButton = MakeButton("تثبيت على هذا الكمبيوتر", 490, 354, false);
            installButton.Click += delegate { InstallLocally(); };

            refreshButton = MakeButton("تحديث القائمة", 490, 404, false);
            refreshButton.Click += delegate { RefreshAccounts(); };

            helpButton = MakeButton("طريقة الاستخدام", 490, 454, false);
            helpButton.Click += delegate { ShowHelp(); };

            statusLabel = new LocalizedLabel
            {
                AutoSize = false,
                Location = new Point(32, 462),
                Size = new Size(432, 60),
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                ForeColor = Color.FromArgb(60, 60, 60)
            };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(accountsLabel);
            Controls.Add(accountsList);
            Controls.Add(launchButton);
            Controls.Add(addButton);
            Controls.Add(shortcutButton);
            Controls.Add(deleteButton);
            Controls.Add(installButton);
            Controls.Add(refreshButton);
            Controls.Add(helpButton);
            Controls.Add(statusLabel);

            var languageButton = new Button
            {
                Text = Localization.IsArabic ? "English" : "العربية",
                Location = new Point(590, 24),
                Size = new Size(120, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            languageButton.Click += delegate
            {
                Localization.Toggle();
                Application.Restart();
            };
            Controls.Add(languageButton);
            Localization.Apply(this);
            languageButton.Text = Localization.IsArabic ? "English" : "العربية";

            Shown += delegate
            {
                RefreshAccounts();
                UpdateInstallationStatus();
            };
        }

        private Button MakeButton(string text, int x, int y, bool primary)
        {
            var button = new LocalizedButton
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(220, 39),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            if (primary)
            {
                button.BackColor = Color.FromArgb(47, 99, 210);
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
            }
            else
            {
                button.BackColor = Color.White;
                button.ForeColor = Color.FromArgb(30, 30, 30);
                button.FlatAppearance.BorderColor = Color.FromArgb(205, 210, 220);
            }

            return button;
        }

        private void RefreshAccounts()
        {
            string selected = accountsList.SelectedItem as string;
            accountsList.Items.Clear();

            foreach (string account in CredentialVault.ListAccounts())
            {
                accountsList.Items.Add(account);
            }

            if (!string.IsNullOrEmpty(selected) && accountsList.Items.Contains(selected))
            {
                accountsList.SelectedItem = selected;
            }
            else if (accountsList.Items.Count > 0)
            {
                accountsList.SelectedIndex = 0;
            }

            statusLabel.Text = accountsList.Items.Count == 0
                ? "لا توجد حسابات محفوظة. اضغط «إضافة حساب جديد» للبدء."
                : "عدد الحسابات المحفوظة: " + accountsList.Items.Count;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = accountsList.SelectedItem != null;
            launchButton.Enabled = hasSelection;
            shortcutButton.Enabled = hasSelection;
            deleteButton.Enabled = hasSelection;
        }

        private void AddAccount()
        {
            using (var dialog = new AccountNameDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                string accountName = dialog.AccountName;
                try
                {
                    AccountOperations.AddAccount(accountName, this);
                    RefreshAccounts();
                    accountsList.SelectedItem = accountName;
                    LocalizedMessageBox.Show(
                        this,
                        "تم حفظ الحساب وإنشاء اختصاره على سطح المكتب.",
                        "اكتملت الإضافة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (OperationCanceledException)
                {
                    statusLabel.Text = "أُلغيت إضافة الحساب وأُعيد الحساب السابق.";
                }
                catch (Exception ex)
                {
                    LocalizedMessageBox.Show(
                        this,
                        "تعذرت إضافة الحساب:\r\n\r\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void LaunchSelectedAccount()
        {
            string account = accountsList.SelectedItem as string;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            try
            {
                AccountOperations.LaunchAccount(account, this);
                statusLabel.Text = "تم تشغيل الحساب: " + account;
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "أُلغي التبديل.";
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر تشغيل الحساب:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CreateSelectedShortcut()
        {
            string account = accountsList.SelectedItem as string;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            try
            {
                string shortcutPath = PortableInstaller.CreateAccountShortcut(account);
                statusLabel.Text = "تم إنشاء الاختصار: " + Path.GetFileName(shortcutPath);
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر إنشاء الاختصار:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DeleteSelectedAccount()
        {
            string account = accountsList.SelectedItem as string;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            DialogResult answer = LocalizedMessageBox.Show(
                this,
                "هل تريد حذف الحساب المحفوظ «" + account + "» من المبدّل؟\r\n\r\nلن تُحذف ملفات المشاريع أو المحادثات.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                CredentialVault.Delete(CredentialVault.AccountTarget(account));
                PortableInstaller.DeleteAccountShortcut(account);
                RefreshAccounts();
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر حذف الحساب:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void InstallLocally()
        {
            try
            {
                string installedPath = PortableInstaller.InstallApplication();
                statusLabel.Text = "تم تثبيت البرنامج محليًا وإنشاء اختصاره على سطح المكتب.";
                LocalizedMessageBox.Show(
                    this,
                    "تم التثبيت بنجاح.\r\n\r\nالموقع:\r\n" + installedPath,
                    "اكتمل التثبيت",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UpdateInstallationStatus();
            }
            catch (Exception ex)
            {
                LocalizedMessageBox.Show(
                    this,
                    "تعذر تثبيت البرنامج:\r\n\r\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateInstallationStatus()
        {
            if (File.Exists(PortableInstaller.InstalledExecutablePath))
            {
                installButton.Text = "تحديث النسخة المثبتة";
            }
            else
            {
                installButton.Text = "تثبيت على هذا الكمبيوتر";
            }
        }

        private void ShowHelp()
        {
            LocalizedMessageBox.Show(
                this,
                "١. ثبّت البرنامج محليًا عند تشغيله من الفلاشة.\r\n\r\n" +
                "٢. اضغط «إضافة حساب جديد» واختر اسمًا مختصرًا.\r\n\r\n" +
                "٣. سجّل الدخول بالحساب داخل Antigravity.\r\n\r\n" +
                "٤. بعد ظهور البريد الصحيح، ارجع إلى رسالة المبدّل واضغط موافق.\r\n\r\n" +
                "٥. لتبديل الحساب لاحقًا، حدده واضغط «تشغيل الحساب المحدد» أو استخدم اختصاره.\r\n\r\n" +
                "الحسابات لا تنتقل داخل الفلاشة؛ يجب تسجيلها مرة واحدة على كل جهاز لأن ويندوز يحمي بيانات الاعتماد لكل جهاز ومستخدم.",
                "طريقة الاستخدام",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    internal sealed class AccountNameDialog : Form
    {
        private readonly TextBox nameBox;
        public string AccountName { get { return nameBox.Text.Trim(); } }

        public AccountNameDialog()
        {
            Text = "اسم الحساب الجديد";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 180);
            Font = new Font("Segoe UI", 10F);

            var label = new Label
            {
                Text = "اكتب اسمًا مختصرًا بحروف إنجليزية أو أرقام أو شرطة فقط:",
                AutoSize = true,
                Location = new Point(24, 22)
            };

            nameBox = new TextBox
            {
                Location = new Point(24, 58),
                Size = new Size(430, 30),
                RightToLeft = RightToLeft.No
            };

            var example = new Label
            {
                Text = "مثال: account3 أو work-account",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(24, 94)
            };

            var ok = new Button
            {
                Text = "موافق",
                DialogResult = DialogResult.OK,
                Location = new Point(266, 130),
                Size = new Size(90, 32)
            };
            ok.Click += delegate
            {
                if (!AccountOperations.IsValidAccountName(AccountName))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "الاسم غير صالح. استخدم حروفًا إنجليزية أو أرقامًا أو شرطة، دون مسافات.",
                        "اسم غير صالح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
                else if (CredentialVault.Exists(CredentialVault.AccountTarget(AccountName)))
                {
                    LocalizedMessageBox.Show(
                        this,
                        "يوجد حساب محفوظ بهذا الاسم. اختر اسمًا مختلفًا.",
                        "الاسم مستخدم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                }
            };

            var cancel = new Button
            {
                Text = "إلغاء",
                DialogResult = DialogResult.Cancel,
                Location = new Point(364, 130),
                Size = new Size(90, 32)
            };

            Controls.Add(label);
            Controls.Add(nameBox);
            Controls.Add(example);
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
            Localization.Apply(this);
        }
    }

    internal static class AccountOperations
    {
        private const string RollbackTarget = "antigravity-switcher:setup-rollback";

        public static bool IsValidAccountName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 40)
            {
                return false;
            }

            if (!char.IsLetterOrDigit(name[0]) || name[0] > 127)
            {
                return false;
            }

            foreach (char character in name)
            {
                bool valid = (character >= 'a' && character <= 'z') ||
                             (character >= 'A' && character <= 'Z') ||
                             (character >= '0' && character <= '9') ||
                             character == '-';
                if (!valid)
                {
                    return false;
                }
            }

            return true;
        }

        public static void AddAccount(string accountName, IWin32Window owner)
        {
            if (!IsValidAccountName(accountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string destinationTarget = CredentialVault.AccountTarget(accountName);
            if (CredentialVault.Exists(destinationTarget))
            {
                throw new InvalidOperationException("يوجد حساب محفوظ بهذا الاسم.");
            }

            if (!CloseAntigravity(owner))
            {
                throw new OperationCanceledException();
            }

            bool hasRollback = false;
            try
            {
                if (CredentialVault.Exists(CredentialVault.CanonicalTarget))
                {
                    CredentialVault.Copy(CredentialVault.CanonicalTarget, RollbackTarget);
                    hasRollback = true;
                }

                CredentialVault.Delete(CredentialVault.CanonicalTarget);
                LaunchAntigravityExecutable();

                while (true)
                {
                    DialogResult result = LocalizedMessageBox.Show(
                        owner,
                        "سجّل الدخول الآن بالحساب الجديد داخل Antigravity.\r\n\r\n" +
                        "بعد ظهور البريد الصحيح في صفحة الحساب، ارجع إلى هذه الرسالة واضغط موافق.\r\n\r\n" +
                        "اضغط إلغاء للتراجع وإعادة الحساب السابق.",
                        "تسجيل الحساب الجديد",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Cancel)
                    {
                        CloseAntigravitySilently();
                        RestoreRollback(hasRollback);
                        throw new OperationCanceledException();
                    }

                    if (CredentialVault.Exists(CredentialVault.CanonicalTarget))
                    {
                        break;
                    }

                    LocalizedMessageBox.Show(
                        owner,
                        "لم يكتمل تسجيل الدخول بعد. أكمل التسجيل ثم اضغط موافق مرة أخرى.",
                        "لم يكتمل التسجيل",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                CredentialVault.Copy(CredentialVault.CanonicalTarget, destinationTarget);
                if (!CredentialVault.Exists(destinationTarget))
                {
                    throw new InvalidOperationException("تعذر التحقق من حفظ الحساب.");
                }

                CredentialVault.Delete(RollbackTarget);
                PortableInstaller.CreateAccountShortcut(accountName);
            }
            catch
            {
                if (CredentialVault.Exists(RollbackTarget))
                {
                    RestoreRollback(true);
                }
                throw;
            }
        }

        public static void LaunchAccount(string accountName, IWin32Window owner)
        {
            if (!IsValidAccountName(accountName))
            {
                throw new InvalidOperationException("اسم الحساب غير صالح.");
            }

            string sourceTarget = CredentialVault.AccountTarget(accountName);
            if (!CredentialVault.Exists(sourceTarget))
            {
                throw new InvalidOperationException("الحساب المطلوب غير محفوظ على هذا الجهاز.");
            }

            if (!CloseAntigravity(owner))
            {
                throw new OperationCanceledException();
            }

            CredentialVault.Copy(sourceTarget, CredentialVault.CanonicalTarget);
            LaunchAntigravityExecutable();
        }

        private static void RestoreRollback(bool hasRollback)
        {
            if (hasRollback && CredentialVault.Exists(RollbackTarget))
            {
                CredentialVault.Copy(RollbackTarget, CredentialVault.CanonicalTarget);
            }
            CredentialVault.Delete(RollbackTarget);
        }

        private static bool CloseAntigravity(IWin32Window owner)
        {
            Process[] processes = Process.GetProcessesByName("Antigravity");
            if (processes.Length == 0)
            {
                return true;
            }

            DialogResult answer = LocalizedMessageBox.Show(
                owner,
                "يجب إغلاق جميع نوافذ Antigravity قبل تبديل الحساب.\r\n\r\n" +
                "احفظ أي عمل جارٍ وانتظر انتهاء المهام، ثم اضغط نعم.",
                "تأكيد إغلاق البرنامج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes)
            {
                return false;
            }

            CloseProcesses(processes);
            return Process.GetProcessesByName("Antigravity").Length == 0;
        }

        private static void CloseAntigravitySilently()
        {
            CloseProcesses(Process.GetProcessesByName("Antigravity"));
        }

        private static void CloseProcesses(Process[] processes)
        {
            foreach (Process process in processes)
            {
                try { process.CloseMainWindow(); }
                catch { }
            }

            DateTime deadline = DateTime.UtcNow.AddSeconds(8);
            while (DateTime.UtcNow < deadline && Process.GetProcessesByName("Antigravity").Length > 0)
            {
                Thread.Sleep(250);
            }

            foreach (Process process in Process.GetProcessesByName("Antigravity"))
            {
                try { process.Kill(); }
                catch { }
            }

            deadline = DateTime.UtcNow.AddSeconds(8);
            while (DateTime.UtcNow < deadline && Process.GetProcessesByName("Antigravity").Length > 0)
            {
                Thread.Sleep(250);
            }

            if (Process.GetProcessesByName("Antigravity").Length > 0)
            {
                throw new InvalidOperationException("تعذر إغلاق البرنامج بالكامل.");
            }
        }

        private static void LaunchAntigravityExecutable()
        {
            string executable = AntigravityLocator.FindExecutable();
            if (string.IsNullOrEmpty(executable))
            {
                throw new FileNotFoundException(
                    "لم يتم العثور على Antigravity. ثبّت البرنامج أولًا ثم حاول مرة أخرى.");
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = executable,
                UseShellExecute = true
            });
        }
    }

    internal static class AntigravityLocator
    {
        public static string FindExecutable()
        {
            var candidates = new List<string>
            {
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "antigravity", "Antigravity.exe"),
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                    "Antigravity", "Antigravity.exe"),
                Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                    "Antigravity", "Antigravity.exe")
            };

            return candidates.FirstOrDefault(File.Exists);
        }
    }

    internal static class PortableInstaller
    {
        public static string InstallDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AntigravityAccountSwitcher");
            }
        }

        public static string InstalledExecutablePath
        {
            get { return Path.Combine(InstallDirectory, "AntigravityAccountSwitcher.exe"); }
        }

        public static string InstallApplication()
        {
            Directory.CreateDirectory(InstallDirectory);
            string currentExecutable = Application.ExecutablePath;

            if (!PathsEqual(currentExecutable, InstalledExecutablePath))
            {
                File.Copy(currentExecutable, InstalledExecutablePath, true);
            }

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string shortcutName = Localization.IsArabic
                ? "مبدّل حسابات Antigravity.lnk"
                : "Antigravity Account Switcher.lnk";
            string appShortcut = Path.Combine(desktop, shortcutName);
            CreateShortcut(appShortcut, InstalledExecutablePath, "", FindIconPath());

            string startMenuFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                "Antigravity Account Switcher");
            Directory.CreateDirectory(startMenuFolder);
            CreateShortcut(
                Path.Combine(startMenuFolder, shortcutName),
                InstalledExecutablePath,
                "",
                FindIconPath());

            return InstalledExecutablePath;
        }

        public static string CreateAccountShortcut(string accountName)
        {
            string executable = File.Exists(InstalledExecutablePath)
                ? InstalledExecutablePath
                : Application.ExecutablePath;

            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string shortcutPath = Path.Combine(desktop, "Antigravity - " + accountName + ".lnk");
            CreateShortcut(
                shortcutPath,
                executable,
                "--launch \"" + accountName + "\"",
                FindIconPath());
            return shortcutPath;
        }

        public static void DeleteAccountShortcut(string accountName)
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string shortcutPath = Path.Combine(desktop, "Antigravity - " + accountName + ".lnk");
            if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
            }
        }

        private static string FindIconPath()
        {
            string antigravity = AntigravityLocator.FindExecutable();
            return string.IsNullOrEmpty(antigravity) ? Application.ExecutablePath : antigravity;
        }

        private static bool PathsEqual(string first, string second)
        {
            return string.Equals(
                Path.GetFullPath(first).TrimEnd('\\'),
                Path.GetFullPath(second).TrimEnd('\\'),
                StringComparison.OrdinalIgnoreCase);
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string arguments, string iconPath)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
            {
                throw new InvalidOperationException("تعذر الوصول إلى خدمة اختصارات ويندوز.");
            }

            object shell = Activator.CreateInstance(shellType);
            try
            {
                object shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    System.Reflection.BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { shortcutPath });

                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember(
                    "TargetPath",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { targetPath });
                shortcutType.InvokeMember(
                    "Arguments",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { arguments });
                shortcutType.InvokeMember(
                    "WorkingDirectory",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { Path.GetDirectoryName(targetPath) });
                shortcutType.InvokeMember(
                    "IconLocation",
                    System.Reflection.BindingFlags.SetProperty,
                    null,
                    shortcut,
                    new object[] { iconPath + ",0" });
                shortcutType.InvokeMember(
                    "Save",
                    System.Reflection.BindingFlags.InvokeMethod,
                    null,
                    shortcut,
                    null);

                Marshal.FinalReleaseComObject(shortcut);
            }
            finally
            {
                Marshal.FinalReleaseComObject(shell);
            }
        }
    }

    internal static class CredentialVault
    {
        public const string CanonicalTarget = "gemini:antigravity";
        private const string AccountPrefix = "antigravity-switcher:";
        private const uint CredTypeGeneric = 1;
        private const int ErrorNotFound = 1168;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct Credential
        {
            public uint Flags;
            public uint Type;
            public IntPtr TargetName;
            public IntPtr Comment;
            public FILETIME LastWritten;
            public uint CredentialBlobSize;
            public IntPtr CredentialBlob;
            public uint Persist;
            public uint AttributeCount;
            public IntPtr Attributes;
            public IntPtr TargetAlias;
            public IntPtr UserName;
        }

        [DllImport("advapi32.dll", EntryPoint = "CredReadW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredRead(
            string target,
            uint type,
            uint flags,
            out IntPtr credential);

        [DllImport("advapi32.dll", EntryPoint = "CredWriteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredWrite(
            [In] ref Credential credential,
            uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredDeleteW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredDelete(
            string target,
            uint type,
            uint flags);

        [DllImport("advapi32.dll", EntryPoint = "CredEnumerateW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CredEnumerate(
            string filter,
            uint flags,
            out uint count,
            out IntPtr credentials);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern void CredFree(IntPtr buffer);

        public static string AccountTarget(string accountName)
        {
            return AccountPrefix + accountName;
        }

        public static bool Exists(string target)
        {
            IntPtr pointer;
            if (!CredRead(target, CredTypeGeneric, 0, out pointer))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == ErrorNotFound)
                {
                    return false;
                }
                throw new Win32Exception(error);
            }

            CredFree(pointer);
            return true;
        }

        public static void Copy(string sourceTarget, string destinationTarget)
        {
            IntPtr pointer;
            if (!CredRead(sourceTarget, CredTypeGeneric, 0, out pointer))
            {
                throw new Win32Exception(
                    Marshal.GetLastWin32Error(),
                    "تعذرت قراءة بيانات اعتماد الحساب.");
            }

            IntPtr destinationName = IntPtr.Zero;
            try
            {
                Credential credential = (Credential)Marshal.PtrToStructure(
                    pointer,
                    typeof(Credential));
                destinationName = Marshal.StringToCoTaskMemUni(destinationTarget);
                credential.TargetName = destinationName;

                if (!CredWrite(ref credential, 0))
                {
                    throw new Win32Exception(
                        Marshal.GetLastWin32Error(),
                        "تعذر حفظ بيانات اعتماد الحساب.");
                }
            }
            finally
            {
                if (destinationName != IntPtr.Zero)
                {
                    Marshal.FreeCoTaskMem(destinationName);
                }
                CredFree(pointer);
            }
        }

        public static void Delete(string target)
        {
            if (!CredDelete(target, CredTypeGeneric, 0))
            {
                int error = Marshal.GetLastWin32Error();
                if (error != ErrorNotFound)
                {
                    throw new Win32Exception(error);
                }
            }
        }

        public static IList<string> ListAccounts()
        {
            var names = new List<string>();
            uint count;
            IntPtr arrayPointer;

            if (!CredEnumerate(AccountPrefix + "*", 0, out count, out arrayPointer))
            {
                int error = Marshal.GetLastWin32Error();
                if (error == ErrorNotFound)
                {
                    return names;
                }
                throw new Win32Exception(error);
            }

            try
            {
                for (int index = 0; index < count; index++)
                {
                    IntPtr credentialPointer = Marshal.ReadIntPtr(
                        arrayPointer,
                        index * IntPtr.Size);
                    Credential credential = (Credential)Marshal.PtrToStructure(
                        credentialPointer,
                        typeof(Credential));
                    string target = Marshal.PtrToStringUni(credential.TargetName);

                    if (!string.IsNullOrEmpty(target) &&
                        target.StartsWith(AccountPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        string name = target.Substring(AccountPrefix.Length);
                        if (!name.Equals("setup-rollback", StringComparison.OrdinalIgnoreCase) &&
                            AccountOperations.IsValidAccountName(name))
                        {
                            names.Add(name);
                        }
                    }
                }
            }
            finally
            {
                CredFree(arrayPointer);
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }
    }
}

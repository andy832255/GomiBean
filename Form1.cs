using BeanfunLogin;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Utility.ModifyRegistry;

namespace GomiBean
{
    public partial class Form1 : Form
    {
        enum LoginMethod : int
        {
            Regular = 0,
            QRCode = 1
        };

        private AccountManager accountManager = null;

        public BeanfunClient bfClient;

        public BeanfunClient.QRCodeClass qrcodeClass;

        private string service_code = "600309", service_region = "A2", service_name = "新瑪奇mabinogi";

        public List<GameService> gameList = new List<GameService>();

        private GamePathDB gamePaths = new GamePathDB();
        private string otp;
        private const int KeepAliveIntervalMilliseconds = 3 * 60 * 1000;
        private readonly System.Windows.Forms.Timer keepAliveTimer;
        private bool keepAliveInProgress;
        private RadioButton qrFullPageMode;
        private RadioButton qrOnlyMode;



        public Form1()
        {
            InitializeComponent();
            Panel qrDisplayPanel = new Panel
            {
                BackColor = Color.FromArgb(27, 34, 45),
                Location = new Point(370, 492),
                Size = new Size(286, 62),
                Padding = new Padding(10, 5, 10, 5)
            };
            Label qrDisplayLabel = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(163, 176, 194),
                Location = new Point(10, 4),
                Text = "QR 登入畫面"
            };
            this.qrFullPageMode = new RadioButton
            {
                AutoSize = true,
                ForeColor = Color.White,
                Location = new Point(10, 31),
                Text = "顯示整頁",
                Checked = Properties.Settings.Default.qrDisplayMode != 1
            };
            this.qrOnlyMode = new RadioButton
            {
                AutoSize = true,
                ForeColor = Color.White,
                Location = new Point(132, 31),
                Text = "只顯示QR",
                Checked = Properties.Settings.Default.qrDisplayMode == 1
            };
            this.qrOnlyMode.CheckedChanged += (sender, args) =>
            {
                if (this.qrOnlyMode.Checked)
                    SaveQrDisplayMode(1);
            };
            this.qrFullPageMode.CheckedChanged += (sender, args) =>
            {
                if (this.qrFullPageMode.Checked)
                    SaveQrDisplayMode(0);
            };
            qrDisplayPanel.Controls.Add(qrDisplayLabel);
            qrDisplayPanel.Controls.Add(this.qrFullPageMode);
            qrDisplayPanel.Controls.Add(this.qrOnlyMode);
            this.Controls.Add(qrDisplayPanel);
            this.keepAliveTimer = new System.Windows.Forms.Timer
            {
                Interval = KeepAliveIntervalMilliseconds
            };
            this.keepAliveTimer.Tick += KeepAliveTimer_Tick;
            Debug.WriteLine("init start");
            init();
            Debug.WriteLine("init end");
            Debug.WriteLine(BeanfunClient.radval);
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsLoggedIn())
                {
                    ConfirmLogout();
                    return;
                }

                if (string.IsNullOrEmpty(passwdInput.Text)) { lblMessage.Text = "請輸入密碼"; return; }
                Sleep.SleepTime = 0;
                Login();
                GetSleepLbl();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void qrLoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsLoggedIn())
                {
                    ConfirmLogout();
                    return;
                }
                Sleep.SleepTime = 0;
                LoginWithQrCode();
                GetSleepLbl();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void copyTokenButton_Click(object sender, EventArgs e)
        {
            string token = this.bfClient == null ? null : this.bfClient.ExportWebToken();
            if (String.IsNullOrEmpty(token))
            {
                this.lblMessage.Text = "請先完成登入，才能複製 Token。";
                return;
            }

            try
            {
                Clipboard.SetText(token);
                this.lblMessage.Text = "登入 Token 已複製；請妥善保管，並盡快在另一台裝置貼上使用。";
            }
            catch (ExternalException)
            {
                this.lblMessage.Text = "無法存取剪貼簿，請稍後再試。";
            }
        }

        private void tokenLoginButton_Click(object sender, EventArgs e)
        {
            string token = this.tokenInput.Text.Trim();
            if (String.IsNullOrEmpty(token))
            {
                this.lblMessage.Text = "請貼上登入 Token。";
                return;
            }

            this.UseWaitCursor = true;
            this.tokenLoginButton.Text = "驗證中...";
            try
            {
                StopKeepAlive();
                this.bfClient = new BeanfunClient();
                if (!this.bfClient.ImportWebToken(token))
                {
                    this.lblMessage.Text = "Token 格式無效。";
                    return;
                }

                // A token is only considered logged in after Beanfun accepts it and
                // returns the game account list.
                this.bfClient.GetAccounts(this.service_code, this.service_region);
                if (this.bfClient.errmsg != null)
                {
                    this.lblMessage.Text = "Token 登入失敗：\n" + this.bfClient.errmsg;
                    return;
                }

                this.tokenInput.Clear();
                SetAccountNameFromSession();
                this.lblMessage.Text = "Token 登入成功";
                StartKeepAlive();
            }
            catch (Exception ex)
            {
                Debug.Write("Token 登入失敗：" + ex.Message + "\n" + ex.StackTrace);
                this.lblMessage.Text = "Token 登入失敗：\n" + ex.Message;
            }
            finally
            {
                this.tokenLoginButton.Text = "使用 Token 登入";
                this.UseWaitCursor = false;
            }
        }

        private void btnGamestart_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.bfClient == null || this.bfClient.accountList.Count == 0)
                {
                    lblMessage.Text = "請先登入";
                    return;
                }
                Sleep.SleepTime = 0;
                GameStart();
                GetSleepLbl();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void btnOneClick_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsLoggedIn())
                {
                    ConfirmLogout();
                    return;
                }
                //讀取
                if (accounts.SelectedIndex != -1)
                {
                    string account = accounts.SelectedItem.ToString();
                    string passwd = accountManager.getPasswordByAccount(account);
                    int method = accountManager.getMethodByAccount(account);

                    if (passwd == null || method == -1) { lblMessage.Text = "帳號記錄讀取失敗。"; }
                    accountInput.Text = account;
                    passwdInput.Text = passwd;
                }

                Sleep.SleepTime = 0;
                //登入
                if (!Login())
                {
                    GetSleepLbl();
                    return;
                }
                GameStart();
                GetSleepLbl();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void GetSleepLbl()
        {
            lblTime.Text = Sleep.SleepTime.ToString();
        }

        #region Login
        private bool LoginWithQrCode()
        {
            Debug.WriteLine("QR code login");
            this.UseWaitCursor = true;
            this.btnQrLogin.Text = "請稍後...";

            try
            {
                StopKeepAlive();
                this.bfClient = new BeanfunClient();
                if (!this.bfClient.BeginQrCodeLogin())
                {
                    this.lblMessage.Text = "QR 登入初始化失敗：\n" + this.bfClient.errmsg;
                    return false;
                }

                this.UseWaitCursor = false;
                using (WebLoginForm webLoginForm =
                    new WebLoginForm(this.bfClient, WebLoginFormMode.QrCode,
                        Properties.Settings.Default.qrDisplayMode == 1))
                {
                    if (webLoginForm.ShowDialog(this) != DialogResult.OK)
                    {
                        this.lblMessage.Text = "QR 登入未完成。";
                        return false;
                    }
                }

                if (!this.bfClient.CompleteInteractiveLogin())
                {
                    this.lblMessage.Text = "QR 登入失敗：\n" + this.bfClient.errmsg;
                    return false;
                }

                this.bfClient.GetAccounts(this.service_code, this.service_region);
                if (this.bfClient.errmsg != null)
                {
                    this.lblMessage.Text = "登入後無法取得遊戲帳號：\n" + this.bfClient.errmsg;
                    return false;
                }

                SetAccountNameFromSession();
                this.lblMessage.Text = "QR Code\n登入成功";
                StartKeepAlive();
                return true;
            }
            catch (Exception ex)
            {
                Debug.Write("QR 登入失敗，未知的錯誤。\n\n" + ex.Message + "\n" + ex.StackTrace);
                this.lblMessage.Text = "QR 登入失敗，未知的錯誤。\n\n" + ex.Message;
                return false;
            }
            finally
            {
                this.btnQrLogin.Text = "QR 登入";
                this.UseWaitCursor = false;
            }
        }

        private bool Login()
        {
            Debug.WriteLine("Login");

            this.UseWaitCursor = true;

            this.loginButton.Text = "請稍後...";

            try
            {
                StopKeepAlive();
                this.bfClient = new BeanfunClient();
                this.bfClient.Login(this.accountInput.Text, this.passwdInput.Text, this.qrcodeClass, this.service_code, this.service_region);
                while (this.bfClient.InteractiveLoginRequired)
                {
                    this.UseWaitCursor = false;
                    using (WebLoginForm webLoginForm = new WebLoginForm(this.bfClient, WebLoginFormMode.Captcha))
                    {
                        if (webLoginForm.ShowDialog(this) != DialogResult.OK)
                        {
                            this.lblMessage.Text = "登入未完成。";
                            return false;
                        }

                        bool loginCompleted = this.bfClient.ContinueInteractiveLogin(
                            this.accountInput.Text,
                            this.passwdInput.Text,
                            webLoginForm.CaptchaToken,
                            webLoginForm.RequestVerificationToken);
                        if (!loginCompleted && !this.bfClient.InteractiveLoginRequired)
                        {
                            this.lblMessage.Text = "登入失敗：\n" + this.bfClient.errmsg;
                            return false;
                        }
                    }
                    this.UseWaitCursor = true;
                }

                if (this.bfClient.InteractiveLoginFinalizationRequired)
                {
                    this.UseWaitCursor = false;
                    using (WebLoginForm webLoginForm = new WebLoginForm(this.bfClient, WebLoginFormMode.CompleteLogin))
                    {
                        if (webLoginForm.ShowDialog(this) != DialogResult.OK ||
                            !this.bfClient.CompleteInteractiveLogin())
                        {
                            this.lblMessage.Text = "登入失敗：\n" +
                                (this.bfClient.errmsg ?? "Beanfun 登入工作階段未完成。");
                            return false;
                        }
                    }
                    this.UseWaitCursor = true;
                }

                if (this.bfClient.errmsg != null)
                {
                    Debug.Write(this.bfClient.errmsg); lblMessage.Text = "登入失敗 : \n" + this.bfClient.errmsg;
                    return false;
                }
                else
                {
                    // Login completed.
                    this.bfClient.GetAccounts(service_code, service_region);
                    if (this.bfClient.errmsg != null)
                    {
                        this.lblMessage.Text = "登入後無法取得遊戲帳號：\n" + this.bfClient.errmsg;
                        return false;
                    }
                    SetAccountNameFromSession();
                    lblMessage.Text = accountInput.Text + "\n登入成功";
                    StartKeepAlive();
                    return true;
                }

            }
            catch (Exception ex)
            {
                Debug.Write("登入失敗，未知的錯誤。\n\n" + ex.Message + "\n" + ex.StackTrace);
                lblMessage.Text = "登入失敗，未知的錯誤。\n\n" + ex.Message + "\n" + ex.StackTrace;
                return false;
            }
            finally
            {
                this.loginButton.Text = "重新登入";
                this.UseWaitCursor = false;
            }
        }
        #endregion

        private void StartKeepAlive()
        {
            this.keepAliveInProgress = false;
            this.keepAliveTimer.Stop();
            this.keepAliveTimer.Start();
            Debug.WriteLine("Beanfun keep-alive started.");
        }

        private void StopKeepAlive()
        {
            if (this.keepAliveTimer == null)
                return;

            this.keepAliveTimer.Stop();
            Debug.WriteLine("Beanfun keep-alive stopped.");
        }

        private bool IsLoggedIn()
        {
            return this.bfClient != null && this.bfClient.accountList != null &&
                this.bfClient.accountList.Count > 0;
        }

        private void SaveQrDisplayMode(int mode)
        {
            Properties.Settings.Default.qrDisplayMode = mode;
            Properties.Settings.Default.Save();
        }

        private bool ConfirmLogout()
        {
            if (!IsLoggedIn())
                return false;

            if (MessageBox.Show(this, "目前已登入 Beanfun，確定要登出嗎？", "確認登出",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return false;

            StopKeepAlive();
            this.bfClient.Logout();
            this.bfClient.InvalidateSession();
            this.bfClient = null;
            this.loginButton.Text = "登入";
            this.lblMessage.Text = "已登出。";
            return true;
        }

        private void SetAccountNameFromSession()
        {
            if (this.bfClient == null || this.bfClient.accountList == null ||
                this.bfClient.accountList.Count == 0)
                return;

            string accountName = this.bfClient.accountList[0].sname;
            if (!String.IsNullOrWhiteSpace(accountName))
                this.accountInput.Text = accountName;
        }

        private async void KeepAliveTimer_Tick(object sender, EventArgs e)
        {
            if (this.keepAliveInProgress || this.bfClient == null)
                return;

            this.keepAliveInProgress = true;
            BeanfunClient client = this.bfClient;
            try
            {
                BeanfunClient.KeepAliveStatus status = await Task.Run(() => client.KeepAlive());
                if (client != this.bfClient || this.IsDisposed || this.Disposing)
                    return;

                if (status == BeanfunClient.KeepAliveStatus.LoggedOut)
                {
                    StopKeepAlive();
                    client.InvalidateSession();
                    this.lblMessage.Text = "Beanfun 登入已逾時，請重新登入。";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Beanfun keep-alive failed: " + ex.Message);
            }
            finally
            {
                this.keepAliveInProgress = false;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopKeepAlive();
            this.keepAliveTimer.Dispose();
            base.OnFormClosed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing &&
                MessageBox.Show(this, "確定要關閉 GomiBean 嗎？", "確認關閉",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        #region GameStart
        private void GameStart()
        {
            Debug.WriteLine("GameStart");
            lblMessage.Text = accountInput.Text + "\n啟動中。。。";

            // The get OTP button.
            if (Properties.Settings.Default.autoSelect == true)
            {
                Properties.Settings.Default.Save();
            }

            //this.getOtpWorker.RunWorkerAsync(listView1.SelectedItems[0].Index);

            // getOTP do work.
            Debug.WriteLine("getOtpWorker start");


            Debug.WriteLine("call GetOTP");
            this.otp = this.bfClient.GetOTP(this.bfClient.accountList[0], this.service_code, this.service_region);
            Debug.WriteLine("call GetOTP done");
            if (this.otp == null)
            {
                Debug.Write("otp == null: " + this.bfClient.errmsg);
                lblMessage.Text = "無法取得遊戲 OTP：\n" +
                    (this.bfClient.errmsg ?? "登入工作階段可能已失效，請重新登入。 ");
                return;
            }

            string procPath = gamePaths.Get(service_name);
            procPath = procPath.ToLower(); //Mabinogi.exe
            string sacc = this.bfClient.accountList[0].sacc;
            string otp = new string(this.otp.Where(c => char.IsLetter(c) || char.IsDigit(c)).ToArray());

            if (!File.Exists(procPath)) { MessageBox.Show("請設定遊戲路徑!"); return; }

            Debug.WriteLine("invalid path:" + procPath);

            if (procPath.Contains("elsword.exe"))
            {
                processStart(procPath, sacc + " " + otp + " TW");
            }
            else if (procPath.Contains("KartRider.exe"))
            {
                processStart(procPath, "-id:" + sacc + " -password:" + otp + " -region:1");
            }
            else if (procPath.Contains("MapleStory.exe"))
            {
                foreach (Process process in Process.GetProcesses())
                {
                    if (process.ProcessName == "MapleStory")
                    {
                        Debug.WriteLine("find game");
                        return;
                    }
                }
                processStart(procPath, "tw.login.maplestory.gamania.com 8484 BeanFun " + sacc + " " + otp);
            }
            else // fallback to default strategy
            {
                processStart(procPath, "/N:" + sacc + " /V:" + otp + " /T:gamania");
            }
            lblMessage.Text = accountInput.Text + "\n啟動遊戲成功";
            return;
        }
        #endregion

        #region init
        public bool init()
        {
            try
            {
                //this.Text = $"BeanfunLogin - v{ currentVersion.Major }.{ currentVersion.Minor }.{ currentVersion.Build } ({ currentVersion.Revision })";
                this.AcceptButton = this.loginButton;
                this.bfClient = null;
                this.accountManager = new AccountManager();

                bool res = accountManager.init();
                if (res == false)
                    Debug.Write("帳號記錄初始化失敗，未知的錯誤。");

                refreshAccountList();
                // Handle settings.
                if (Properties.Settings.Default.rememberAccount == true)
                    this.accountInput.Text = Properties.Settings.Default.AccountID;
                if (Properties.Settings.Default.rememberPwd == true)
                {
                    //this.rememberAccount.Enabled = false;
                    // Load password.
                    if (File.Exists("UserState.dat"))
                    {
                        try
                        {
                            Byte[] cipher = File.ReadAllBytes("UserState.dat");
                            string entropy = Properties.Settings.Default.entropy;
                            byte[] plaintext = ProtectedData.Unprotect(cipher, Encoding.UTF8.GetBytes(entropy), DataProtectionScope.CurrentUser);
                            this.passwdInput.Text = System.Text.Encoding.UTF8.GetString(plaintext);
                        }
                        catch
                        {
                            File.Delete("UserState.dat");
                        }
                    }
                }

                if (gamePaths.Get("新楓之谷") == "")
                {
                    ModifyRegistry myRegistry = new ModifyRegistry();
                    myRegistry.BaseRegistryKey = Registry.CurrentUser;
                    myRegistry.SubKey = "Software\\Gamania\\MapleStory";
                    if (myRegistry.Read("Path") != "")
                    {
                        gamePaths.Set("新楓之谷", myRegistry.Read("Path"));
                        gamePaths.Save();
                    }
                }

                if (this.accountInput.Text == "")
                    this.ActiveControl = this.accountInput;
                else if (this.passwdInput.Text == "")
                    this.ActiveControl = this.passwdInput;

                return true;
            }
            catch (Exception e)
            {
                Debug.Write("初始化失敗，未知的錯誤。" + e.Message);
                lblMessage.Text = "初始化失敗，未知的錯誤。\n" + e.Message;
                return false;
            }
        }
        #endregion

        private void refreshAccountList()
        {
            string[] accArray = accountManager.getAccountList();
            accounts.Items.Clear();
            accounts.Items.AddRange(accArray);
        }

        // Building ciphertext by 3DES.
        private byte[] ciphertext(string plaintext, string key)
        {
            byte[] plainByte = Encoding.UTF8.GetBytes(plaintext);
            byte[] entropy = Encoding.UTF8.GetBytes(key);
            return ProtectedData.Protect(plainByte, entropy, DataProtectionScope.CurrentUser);
        }

        private void import_Click(object sender, EventArgs e)
        {
            // Only Regular login is working, QRCode doesn't need to keep account or password.
            bool res = accountManager.addAccount(accountInput.Text, passwdInput.Text, (int)LoginMethod.Regular);
            if (res == false)
                lblMessage.Text = "帳號記錄新增失敗";
            refreshAccountList();
        }
        /// <summary>
        ///  Read account from account manager and fill in to account/password input box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void export_Click(object sender, EventArgs e)
        {
            if (accounts.SelectedIndex != -1)
            {
                string account = accounts.SelectedItem.ToString();
                string passwd = accountManager.getPasswordByAccount(account);
                int method = accountManager.getMethodByAccount(account);

                if (passwd == null || method == -1)
                {
                    lblMessage.Text = "帳號記錄讀取失敗。";
                }

                accountInput.Text = account;
                passwdInput.Text = passwd;
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            ListBox.SelectedObjectCollection selectedItems = new ListBox.SelectedObjectCollection(accounts);
            selectedItems = accounts.SelectedItems;

            if (accounts.SelectedIndex != -1)
            {
                for (int i = selectedItems.Count - 1; i >= 0; i--)
                {
                    accountManager.removeAccount(accounts.GetItemText(selectedItems[i]));
                    refreshAccountList();
                }
            }
        }

        private void radHK_CheckedChanged(object sender, EventArgs e)
        {
            if (radHK.Checked)
            {
                BeanfunClient.radval = "HK";
                this.btnQrLogin.Enabled = false;
            }
            Debug.WriteLine(BeanfunClient.radval);
        }

        private void radTW_CheckedChanged(object sender, EventArgs e)
        {
            if (radTW.Checked)
            {
                BeanfunClient.radval = "TW";
                this.btnQrLogin.Enabled = true;
            }
            Debug.WriteLine(BeanfunClient.radval);
        }

        private void processStart(string prog, string arg)
        {
            try
            {
                Debug.WriteLine("try open game");
                ProcessStartInfo psInfo = new ProcessStartInfo();
                psInfo.FileName = prog;
                psInfo.Arguments = arg;
                psInfo.WorkingDirectory = Path.GetDirectoryName(prog);
                Process.Start(psInfo);
                Debug.WriteLine("try open game done");
            }
            catch
            {
                Debug.Write("啟動失敗，請嘗試手動以系統管理員身分啟動遊戲。");
            }
        }

        //設定遊戲路徑
        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            string identName = "新瑪奇mabinogi";
            string binaryName = gamePaths.GetAlias(identName);
            if (binaryName == identName) binaryName = "*.exe";
            openFileDialog.Filter = String.Format("{0} ({1})|{1}|All files (*.*)|*.*", identName, binaryName);
            openFileDialog.Title = "Set Path.";
            openFileDialog.InitialDirectory = gamePaths.Get(identName);

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = openFileDialog.FileName;
                gamePaths.Set(identName, file);
                gamePaths.Save();
            }
        }

    }
}

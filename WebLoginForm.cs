using BeanfunLogin;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GomiBean
{
    internal enum WebLoginFormMode
    {
        Captcha,
        CompleteLogin,
        QrCode
    }

    internal sealed class WebLoginForm : Form
    {
        private static readonly Uri[] BeanfunCookieUris =
        {
            new Uri("https://tw.beanfun.com/"),
            new Uri("https://tw.newlogin.beanfun.com/"),
            new Uri("https://login.beanfun.com/")
        };

        private readonly BeanfunClient client;
        private readonly WebLoginFormMode mode;
        private readonly WebView2 webView;
        private readonly Label statusLabel;
        private readonly Button cancelButton;
        private readonly Timer captchaPollTimer;
        private bool checkingCaptcha;
        private bool completingCaptcha;

        public string CaptchaToken { get; private set; }
        public string RequestVerificationToken { get; private set; }

        public WebLoginForm(BeanfunClient client, WebLoginFormMode mode)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.mode = mode;

            this.Text = "Beanfun reCAPTCHA 驗證";
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(520, 360);
            this.ClientSize = new Size(640, 460);

            this.statusLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(12, 0, 12, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = String.IsNullOrEmpty(this.client.errmsg)
                    ? "請完成下方 reCAPTCHA；驗證後視窗會自動關閉。"
                    : this.client.errmsg + " 完成後視窗會自動關閉。"
            };

            this.cancelButton = new Button
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                Text = "取消登入"
            };
            this.cancelButton.Click += (sender, args) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = Color.White
            };

            if (this.mode == WebLoginFormMode.CompleteLogin)
            {
                this.Text = "Beanfun login";
                this.statusLabel.Text = "Completing Beanfun login automatically...";
                this.ClientSize = new Size(460, 120);
                this.MinimumSize = new Size(420, 150);
                this.webView.Visible = false;
            }
            else if (this.mode == WebLoginFormMode.QrCode)
            {
                this.Text = "Beanfun QR code login";
                this.statusLabel.Text =
                    "Use the beanfun! app to scan the QR code. This window closes automatically after login.";
                this.ClientSize = new Size(640, 650);
                this.MinimumSize = new Size(520, 520);
            }

            this.captchaPollTimer = new Timer { Interval = 400 };
            this.captchaPollTimer.Tick += CaptchaPollTimer_Tick;

            this.Controls.Add(this.webView);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.statusLabel);
            this.Shown += WebLoginForm_Shown;
        }

        private async void WebLoginForm_Shown(object sender, EventArgs e)
        {
            try
            {
                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "GomiBean",
                    "WebView2");
                CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(
                    browserExecutableFolder: null,
                    userDataFolder: userDataFolder);

                await this.webView.EnsureCoreWebView2Async(environment);
                this.webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
                this.webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
                this.webView.CoreWebView2.CookieManager.DeleteAllCookies();
                ImportClientCookies();

                this.webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                this.webView.CoreWebView2.Navigate(
                    this.mode == WebLoginFormMode.CompleteLogin
                        ? "https://login.beanfun.com/Login/SendLogin"
                        : this.client.InteractiveLoginUrl);
            }
            catch (WebView2RuntimeNotFoundException)
            {
                ShowInitializationError("找不到 Microsoft Edge WebView2 Runtime，請先安裝後再試。");
            }
            catch (Exception ex)
            {
                ShowInitializationError("無法開啟 Beanfun 登入視窗：" + ex.Message);
            }
        }

        private void ImportClientCookies()
        {
            CoreWebView2CookieManager cookieManager = this.webView.CoreWebView2.CookieManager;
            HashSet<string> importedCookies = new HashSet<string>(StringComparer.Ordinal);

            foreach (Uri uri in BeanfunCookieUris)
            {
                foreach (Cookie cookie in this.client.GetCookiesForUri(uri))
                {
                    string cookieKey = cookie.Domain + "\n" + cookie.Path + "\n" + cookie.Name;
                    if (!importedCookies.Add(cookieKey))
                        continue;

                    CoreWebView2Cookie webViewCookie = cookieManager.CreateCookie(
                        cookie.Name,
                        cookie.Value,
                        cookie.Domain,
                        String.IsNullOrEmpty(cookie.Path) ? "/" : cookie.Path);
                    webViewCookie.IsHttpOnly = cookie.HttpOnly;
                    webViewCookie.IsSecure = cookie.Secure;
                    if (cookie.Expires != DateTime.MinValue)
                        webViewCookie.Expires = cookie.Expires;

                    cookieManager.AddOrUpdateCookie(webViewCookie);
                }
            }
        }

        private void CoreWebView2_NavigationCompleted(
            object sender,
            CoreWebView2NavigationCompletedEventArgs e)
        {
            if (this.completingCaptcha)
                return;

            if (this.mode == WebLoginFormMode.CompleteLogin ||
                this.mode == WebLoginFormMode.QrCode)
            {
                if (this.mode == WebLoginFormMode.CompleteLogin)
                {
                    this.statusLabel.Text = e.IsSuccess
                        ? "Waiting for the Beanfun login session..."
                        : "The Beanfun page reported a navigation error; checking the session...";
                }
                else if (!e.IsSuccess)
                {
                    this.statusLabel.Text =
                        "The Beanfun QR page reported a navigation error. You can cancel and try again.";
                }
                this.captchaPollTimer.Start();
                return;
            }

            if (!e.IsSuccess)
            {
                this.statusLabel.Text = "Beanfun 頁面載入失敗，請檢查網路後重試。";
                return;
            }

            this.statusLabel.Text = "請只完成 reCAPTCHA；帳號與密碼會由 GomiBean 自動送出。";
            this.captchaPollTimer.Start();
        }

        private async void CaptchaPollTimer_Tick(object sender, EventArgs e)
        {
            if (this.checkingCaptcha || this.completingCaptcha || this.webView.CoreWebView2 == null)
                return;

            this.checkingCaptcha = true;
            try
            {
                if (this.mode == WebLoginFormMode.CompleteLogin ||
                    this.mode == WebLoginFormMode.QrCode)
                {
                    await TryCompleteLogin();
                    return;
                }

                string script =
                    "(function(){" +
                    "var container=document.getElementById('recaptcha-container');" +
                    "if(container){" +
                    "container.style.setProperty('position','fixed','important');" +
                    "container.style.setProperty('inset','0','important');" +
                    "container.style.setProperty('z-index','1000','important');" +
                    "container.style.setProperty('background','#fff','important');" +
                    "container.style.setProperty('display','flex','important');" +
                    "container.style.setProperty('align-items','center','important');" +
                    "container.style.setProperty('justify-content','center','important');" +
                    "}" +
                    "var tokenInput=document.querySelector('input[name=\"__RequestVerificationToken\"]');" +
                    "var captcha='';" +
                    "try{" +
                    "var api=window.grecaptcha&&(window.grecaptcha.enterprise||window.grecaptcha);" +
                    "if(api&&typeof api.getResponse==='function'){captcha=api.getResponse()||'';}" +
                    "}catch(e){}" +
                    "return {captcha:captcha,requestVerificationToken:tokenInput?tokenInput.value:''};" +
                    "})()";

                string probeResult = await this.webView.CoreWebView2.ExecuteScriptAsync(script);
                if (String.IsNullOrEmpty(probeResult) || probeResult == "null")
                    return;

                JObject probe = JObject.Parse(probeResult);
                string captchaToken = (string)probe["captcha"];
                if (String.IsNullOrEmpty(captchaToken))
                    return;

                this.completingCaptcha = true;
                this.captchaPollTimer.Stop();
                this.statusLabel.Text = "reCAPTCHA 已通過，正在繼續登入…";
                this.CaptchaToken = captchaToken;
                this.RequestVerificationToken = (string)probe["requestVerificationToken"];
                await ExportBeanfunCookies();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                this.statusLabel.Text = "讀取 reCAPTCHA 狀態失敗：" + ex.Message;
            }
            finally
            {
                this.checkingCaptcha = false;
            }
        }

        private async Task TryCompleteLogin()
        {
            IReadOnlyList<CoreWebView2Cookie> cookies =
                await this.webView.CoreWebView2.CookieManager.GetCookiesAsync(null);

            bool hasWebToken = false;
            foreach (CoreWebView2Cookie cookie in cookies)
            {
                if (String.Equals(cookie.Name, "bfWebToken", StringComparison.OrdinalIgnoreCase) &&
                    !String.IsNullOrEmpty(cookie.Value) &&
                    !String.IsNullOrEmpty(cookie.Domain) &&
                    cookie.Domain.TrimStart('.').EndsWith("beanfun.com", StringComparison.OrdinalIgnoreCase))
                {
                    hasWebToken = true;
                    break;
                }
            }

            if (!hasWebToken)
                return;

            this.completingCaptcha = true;
            this.captchaPollTimer.Stop();
            this.statusLabel.Text = "Beanfun login completed.";
            await ExportBeanfunCookies();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private async Task ExportBeanfunCookies()
        {
            IReadOnlyList<CoreWebView2Cookie> cookies =
                await this.webView.CoreWebView2.CookieManager.GetCookiesAsync(null);

            foreach (CoreWebView2Cookie cookie in cookies)
            {
                if (String.IsNullOrEmpty(cookie.Domain) ||
                    !cookie.Domain.TrimStart('.').EndsWith("beanfun.com", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Cookie systemCookie = new Cookie(
                    cookie.Name,
                    cookie.Value,
                    String.IsNullOrEmpty(cookie.Path) ? "/" : cookie.Path,
                    cookie.Domain)
                {
                    HttpOnly = cookie.IsHttpOnly,
                    Secure = cookie.IsSecure
                };
                if (!cookie.IsSession && cookie.Expires != DateTime.MinValue)
                    systemCookie.Expires = cookie.Expires;

                this.client.ImportCookie(systemCookie);
            }
        }

        private void ShowInitializationError(string message)
        {
            this.statusLabel.Text = message;
            this.webView.Visible = false;
            MessageBox.Show(this, message, "WebView2", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.captchaPollTimer.Stop();
            this.captchaPollTimer.Dispose();
            base.OnFormClosed(e);
        }
    }
}

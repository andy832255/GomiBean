using BeanfunLogin;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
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
        private readonly bool showQrOnly;
        private readonly PictureBox qrPictureBox;
        private bool checkingCaptcha;
        private bool completingCaptcha;
        private bool capturingQrCode;
        private bool qrCodeCaptured;
        private bool loginSucceeded;

        public string CaptchaToken { get; private set; }
        public string RequestVerificationToken { get; private set; }

        public WebLoginForm(BeanfunClient client, WebLoginFormMode mode, bool showQrOnly = false)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
            this.mode = mode;
            this.showQrOnly = showQrOnly;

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
            this.qrPictureBox = new PictureBox
            {
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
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
                this.Text = "GomiBean · QR Code 登入";
                this.statusLabel.Text = "請使用 beanfun! App 掃描 QR Code，登入成功後視窗會自動關閉。";
                this.ClientSize = new Size(760, 700);
                this.MinimumSize = new Size(560, 480);
                this.MaximizeBox = true;
            }

            this.captchaPollTimer = new Timer { Interval = 400 };
            this.captchaPollTimer.Tick += CaptchaPollTimer_Tick;

            this.Controls.Add(this.webView);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.qrPictureBox);
            if (this.mode == WebLoginFormMode.QrCode)
                ConfigureQrModernUi();
            this.Shown += WebLoginForm_Shown;
        }

        private void ConfigureQrModernUi()
        {
            Color background = Color.FromArgb(18, 23, 32);
            Color surface = Color.FromArgb(27, 34, 45);
            Color muted = Color.FromArgb(163, 176, 194);
            this.BackColor = background;
            this.ForeColor = Color.White;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 86,
                BackColor = background,
                Padding = new Padding(22, 12, 22, 8)
            };
            Label title = new Label
            {
                Dock = DockStyle.Top,
                Height = 31,
                Text = "掃描 QR Code 登入",
                Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.statusLabel.Dock = DockStyle.Fill;
            this.statusLabel.Height = 0;
            this.statusLabel.Padding = Padding.Empty;
            this.statusLabel.Font = new Font("Microsoft JhengHei UI", 9F);
            this.statusLabel.ForeColor = muted;
            this.statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            header.Controls.Add(this.statusLabel);
            header.Controls.Add(title);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 62,
                BackColor = surface,
                Padding = new Padding(16, 10, 20, 10)
            };
            this.cancelButton.Dock = DockStyle.Right;
            this.cancelButton.Width = 132;
            this.cancelButton.Height = 38;
            this.cancelButton.FlatStyle = FlatStyle.Flat;
            this.cancelButton.FlatAppearance.BorderColor = Color.FromArgb(69, 82, 101);
            this.cancelButton.FlatAppearance.BorderSize = 1;
            this.cancelButton.BackColor = Color.FromArgb(39, 49, 64);
            this.cancelButton.ForeColor = Color.White;
            this.cancelButton.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Bold);
            this.cancelButton.Text = "取消登入";
            footer.Controls.Add(this.cancelButton);

            Panel webHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(10)
            };
            this.webView.Dock = DockStyle.Fill;
            this.webView.DefaultBackgroundColor = Color.White;
            this.qrPictureBox.Dock = DockStyle.Fill;
            this.qrPictureBox.BackColor = Color.White;
            webHost.Controls.Add(this.webView);
            webHost.Controls.Add(this.qrPictureBox);

            this.Controls.Clear();
            this.Controls.Add(webHost);
            this.Controls.Add(footer);
            this.Controls.Add(header);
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
                    this.statusLabel.Text = "Beanfun 登入頁載入失敗，請檢查網路後重試。";
                }
                else
                {
                    ExpandQrLoginPage();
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

        private async void ExpandQrLoginPage()
        {
            if (this.mode != WebLoginFormMode.QrCode || !this.showQrOnly ||
                this.webView.CoreWebView2 == null || this.qrCodeCaptured)
                return;

            try
            {
                await this.webView.CoreWebView2.ExecuteScriptAsync(
                    "(function(){" +
                    "var meta=document.querySelector('meta[name=viewport]');" +
                    "if(!meta){meta=document.createElement('meta');meta.name='viewport';document.head.appendChild(meta);}" +
                    "meta.content='width=device-width,initial-scale=1,maximum-scale=1';" +
                    "document.documentElement.style.setProperty('overflow-x','hidden','important');" +
                    "document.body.style.setProperty('min-height','100vh','important');" +
                    "document.body.style.setProperty('overflow-x','hidden','important');" +
                    "var nodes=document.querySelectorAll('body *');" +
                    "for(var i=0;i<nodes.length;i++){" +
                    "var el=nodes[i],r=el.getBoundingClientRect();" +
                    "if(r.width>0&&r.height>0&&r.width<220&&r.height<220&&" +
                    "(el.tagName==='IMG'||el.tagName==='CANVAS'||el.tagName==='SVG')){" +
                    "el.style.setProperty('max-width','min(64vw,420px)','important');" +
                    "el.style.setProperty('max-height','min(64vw,420px)','important');" +
                    "}}" +
                    "})() ");

                if (this.showQrOnly && !this.capturingQrCode)
                    await CaptureQrCodeFromPage();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Unable to expand Beanfun QR page: " + ex.Message);
            }
        }

        private async Task CaptureQrCodeFromPage()
        {
            this.capturingQrCode = true;
            try
            {
                string boundsJson = await this.webView.CoreWebView2.ExecuteScriptAsync(
                    "(function(){var e=document.querySelector('#theQrCodeImg');" +
                    "if(!e){e=document.querySelector('img[id*=qr i],img[src*=qr i],canvas[id*=qr i]');}" +
                    "if(!e)return null;e.scrollIntoView({block:'center',inline:'center'});" +
                    "var r=e.getBoundingClientRect();" +
                    "if(r.width<80||r.height<80)return null;" +
                    "return {x:r.left,y:r.top,w:r.width,h:r.height,d:window.devicePixelRatio||1};})()");
                if (String.IsNullOrEmpty(boundsJson) || boundsJson == "null")
                    return;

                JObject bounds = JObject.Parse(boundsJson);
                double scale = (double)bounds["d"];
                Rectangle crop = new Rectangle(
                    (int)((double)bounds["x"] * scale),
                    (int)((double)bounds["y"] * scale),
                    (int)((double)bounds["w"] * scale),
                    (int)((double)bounds["h"] * scale));
                using (MemoryStream screenshot = new MemoryStream())
                {
                    await this.webView.CoreWebView2.CapturePreviewAsync(
                        CoreWebView2CapturePreviewImageFormat.Png, screenshot);
                    screenshot.Position = 0;
                    using (Bitmap source = new Bitmap(screenshot))
                    {
                        Rectangle clipped = Rectangle.Intersect(crop,
                            new Rectangle(0, 0, source.Width, source.Height));
                        if (clipped.Width < 80 || clipped.Height < 80)
                            return;
                        Bitmap qr = source.Clone(clipped, source.PixelFormat);
                        Image previous = this.qrPictureBox.Image;
                        this.qrPictureBox.Image = qr;
                        if (previous != null)
                            previous.Dispose();
                    }
                }

                this.qrPictureBox.Bounds = this.webView.Bounds;
                this.qrPictureBox.Visible = true;
                this.qrPictureBox.BringToFront();
                this.qrCodeCaptured = true;
                this.statusLabel.Text = "請使用 beanfun! App 掃描 QR Code；登入成功後視窗會自動關閉。";
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Unable to capture Beanfun QR code: " + ex.Message);
                this.statusLabel.Text = "無法擷取 QR Code，請改用整頁模式或重新載入。";
            }
            finally
            {
                this.capturingQrCode = false;
            }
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
                    if (this.mode == WebLoginFormMode.QrCode && this.showQrOnly && !this.qrCodeCaptured)
                        await CaptureQrCodeFromPage();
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
                this.loginSucceeded = true;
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
            this.loginSucceeded = true;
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.mode == WebLoginFormMode.QrCode &&
                !this.loginSucceeded &&
                e.CloseReason == CloseReason.UserClosing &&
                MessageBox.Show(this, "確定要取消 QR Code 登入嗎？", "確認取消登入",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.captchaPollTimer.Stop();
            this.captchaPollTimer.Dispose();
            if (this.qrPictureBox.Image != null)
            {
                this.qrPictureBox.Image.Dispose();
                this.qrPictureBox.Image = null;
            }
            base.OnFormClosed(e);
        }
    }
}

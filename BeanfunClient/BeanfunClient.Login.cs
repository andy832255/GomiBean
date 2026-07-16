using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Threading;
using Newtonsoft.Json;

namespace BeanfunLogin
{
    public partial class BeanfunClient : WebClient
    {
        public static string radval = "TW";
        public bool InteractiveLoginRequired { get; private set; }
        public bool InteractiveLoginFinalizationRequired { get; private set; }
        public string InteractiveLoginUrl { get; private set; }

        private enum TaiwanInteractiveLoginStage
        {
            None,
            CheckAccount,
            SubmitPassword
        }

        private TaiwanInteractiveLoginStage interactiveLoginStage;
        private string interactiveRequestVerificationToken;

        private string RegularLogin(string id, string pass, string skey)
        {
            if (radval == "TW")
                return TaiwanRegularLogin(id, pass, skey);

            const string loginHost = "login.hk.beanfun.com";
            try
            {
                //string response = this.DownloadString($"https://{loginHost}/login/id-pass_form{(radval == "HK" ? "_newBF.aspx?otp1" : ".aspx?skey")}={skey}");
                //SleepRandom();

                //Regex regex = new Regex("id=\"__VIEWSTATE\" value=\"(.*)\" />");
                //if (!regex.IsMatch(response))
                //{ this.errmsg = "LoginNoViewstate"; return null; }
                //string viewstate = regex.Match(response).Groups[1].Value;

                //regex = new Regex("id=\"__EVENTVALIDATION\" value=\"(.*)\" />");
                //if (!regex.IsMatch(response))
                //{ this.errmsg = "LoginNoEventvalidation"; return null; }
                //string eventvalidation = regex.Match(response).Groups[1].Value;
                //regex = new Regex("id=\"__VIEWSTATEGENERATOR\" value=\"(.*)\" />");
                //if (!regex.IsMatch(response))
                //{ this.errmsg = "LoginNoViewstateGenerator"; return null; }
                //string viewstateGenerator = regex.Match(response).Groups[1].Value;

                string response = this.DownloadString($"https://{loginHost}/login/id-pass_form{(radval == "HK" ? "_newBF.aspx?otp1" : ".aspx?skey")}={skey}");
                Regex regex = new Regex("id=\"__VIEWSTATE\" value=\"(.*)\" />");
                if (!regex.IsMatch(response))
                { this.errmsg = "LoginNoViewstate"; return null; }
                string viewstate = regex.Match(response).Groups[1].Value;

                regex = new Regex("id=\"__EVENTVALIDATION\" value=\"(.*)\" />");
                if (!regex.IsMatch(response))
                { this.errmsg = "LoginNoEventvalidation"; return null; }
                string eventvalidation = regex.Match(response).Groups[1].Value;
                regex = new Regex("id=\"__VIEWSTATEGENERATOR\" value=\"(.*)\" />");
                if (!regex.IsMatch(response))
                { this.errmsg = "LoginNoViewstateGenerator"; return null; }
                string viewstateGenerator = regex.Match(response).Groups[1].Value;

                NameValueCollection payload = new NameValueCollection();
                //payload.Add("__EVENTTARGET", "");
                //payload.Add("__EVENTARGUMENT", "");
                //payload.Add("__VIEWSTATE", viewstate);
                //payload.Add("__VIEWSTATEGENERATOR", viewstateGenerator);
                //if (radval == "HK") payload.Add("__VIEWSTATEENCRYPTED", "");
                //payload.Add("__EVENTVALIDATION", eventvalidation);
                //payload.Add("t_AccountID", id);
                //payload.Add("t_Password", pass);

                payload.Add("__EVENTTARGET", "");
                payload.Add("__EVENTARGUMENT", "");
                payload.Add("__VIEWSTATE", viewstate);
                payload.Add("__VIEWSTATEGENERATOR", viewstateGenerator);
                if (radval == "HK") payload.Add("__VIEWSTATEENCRYPTED", "");
                payload.Add("__EVENTVALIDATION", eventvalidation);
                payload.Add("t_AccountID", id);
                payload.Add("t_Password", pass);
                payload.Add("btn_login", "登入");

                //response = Encoding.UTF8.GetString(this.UploadValues($"https://{loginHost}/login/id-pass_form{(radval == "HK" ? "_newBF.aspx?otp1" : ".aspx?skey")}={skey}", payload));
                response = this.UploadString($"https://{loginHost}/login/id-pass_form{(radval == "HK" ? "_newBF.aspx?otp1" : ".aspx?skey")}={skey}", payload);
                SleepRandom();

                if (response.Contains("RELOAD_CAPTCHA_CODE") && response.Contains("alert"))
                { this.errmsg = "LoginAdvanceCheck"; return null; }

                regex = new Regex("akey=(.*)");
                //if (!regex.IsMatch(this.ResponseUri.ToString()))
                //{ this.errmsg = "LoginNoAkey"; return null; }
                //string akey = regex.Match(this.ResponseUri.ToString()).Groups[1].Value;
                if (!regex.IsMatch(this.ResponseUri.ToString()))
                {
                    this.errmsg = "LoginNoAkey";
                    regex = new Regex("<script type=\"text/javascript\">\\$\\(function\\(\\){MsgBox.Show\\('(.*)'\\);}\\);</script>");
                    if (regex.IsMatch(response))
                    { this.errmsg = regex.Match(response).Groups[1].Value; }
                    else
                    {
                        regex = new Regex("pollRequest\\(\"([^\"]*)\",\"(\\w+)\",\"([^\"]+)\"\\);");
                        if (regex.IsMatch(response))
                        { this.errmsg = regex.Match(response).Groups[1].Value + "\",\"" + regex.Match(response).Groups[3].Value; string LoginToken = regex.Match(response).Groups[2].Value; }
                    }
                    return null;
                }
                string akey = regex.Match(this.ResponseUri.ToString()).Groups[1].Value;

                return akey;
            }
            catch (Exception e)
            {
                this.errmsg = "LoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                return null;
            }
        }

        private string TaiwanRegularLogin(string id, string pass, string skey)
        {
            const string loginHost = "https://login.beanfun.com";

            try
            {
                string loginPageUrl = loginHost + "/Login/Index?pSKey=" + Uri.EscapeDataString(skey);
                this.InteractiveLoginUrl = loginPageUrl;
                string response = this.DownloadString(loginPageUrl);
                SleepRandom();

                string requestVerificationToken = GetInputValue(response, "__RequestVerificationToken");
                if (String.IsNullOrEmpty(requestVerificationToken))
                {
                    this.errmsg = "LoginNoRequestVerificationToken";
                    return null;
                }

                this.interactiveRequestVerificationToken = requestVerificationToken;
                this.Headers.Set("RequestVerificationToken", requestVerificationToken);

                JObject initResult = ParseLoginApiResponse(
                    this.DownloadString(loginHost + "/Login/InitLogin"));
                if (initResult == null)
                    return null;

                if (IsRecaptchaRequired(initResult))
                {
                    RequireInteractiveLogin(
                        "請完成帳號驗證所需的 reCAPTCHA。",
                        TaiwanInteractiveLoginStage.CheckAccount);
                    return null;
                }

                if ((int?)initResult["ResultCode"] == 0)
                {
                    SetLoginApiError(initResult, TaiwanInteractiveLoginStage.CheckAccount);
                    return null;
                }

                if (!CheckTaiwanAccountType(id, String.Empty))
                    return null;

                return SubmitTaiwanPassword(id, pass, String.Empty);
            }
            catch (Exception e)
            {
                this.errmsg = "LoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                return null;
            }
            finally
            {
                this.Headers.Remove("RequestVerificationToken");
            }
        }

        public bool ContinueInteractiveLogin(
            string id,
            string pass,
            string captchaToken,
            string requestVerificationToken)
        {
            if (String.IsNullOrEmpty(captchaToken))
            {
                this.errmsg = "LoginNoCaptchaToken";
                return false;
            }

            if (!String.IsNullOrEmpty(requestVerificationToken))
                this.interactiveRequestVerificationToken = requestVerificationToken;

            this.InteractiveLoginRequired = false;
            this.errmsg = null;
            this.Headers.Set("RequestVerificationToken", this.interactiveRequestVerificationToken);

            try
            {
                if (this.interactiveLoginStage == TaiwanInteractiveLoginStage.CheckAccount)
                {
                    if (!CheckTaiwanAccountType(id, captchaToken))
                        return false;

                    // Beanfun resets the widget after account validation, so the
                    // password request needs a fresh human-issued token.
                    RequireInteractiveLogin(
                        "請完成密碼驗證所需的 reCAPTCHA。",
                        TaiwanInteractiveLoginStage.SubmitPassword);
                    return false;
                }

                if (this.interactiveLoginStage != TaiwanInteractiveLoginStage.SubmitPassword)
                {
                    this.errmsg = "LoginInvalidInteractiveStage";
                    return false;
                }

                if (SubmitTaiwanPassword(id, pass, captchaToken) == null)
                    return false;

                this.interactiveLoginStage = TaiwanInteractiveLoginStage.None;
                return true;
            }
            catch (Exception e)
            {
                this.errmsg = "LoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                return false;
            }
            finally
            {
                this.Headers.Remove("RequestVerificationToken");
            }
        }

        private bool CheckTaiwanAccountType(string id, string captchaToken)
        {
            const string loginHost = "https://login.beanfun.com";
            JObject accountTypeResult = ParseLoginApiResponse(
                UploadJson(loginHost + "/Login/CheckAccountType", new
                {
                    Account = id,
                    Captcha = captchaToken
                }));
            if (accountTypeResult == null)
                return false;

            if ((int?)accountTypeResult["ResultCode"] != 1)
            {
                SetLoginApiError(accountTypeResult, TaiwanInteractiveLoginStage.CheckAccount);
                return false;
            }

            if ((bool?)accountTypeResult.SelectToken("ResultData.IsGamaPass") == true)
            {
                this.errmsg = "此帳號已改用 Gama Pass，無法使用已儲存的 Beanfun 帳號密碼直接登入。";
                return false;
            }

            return true;
        }

        private string SubmitTaiwanPassword(string id, string pass, string captchaToken)
        {
            const string loginHost = "https://login.beanfun.com";
            JObject loginResult = ParseLoginApiResponse(
                UploadJson(loginHost + "/Login/AccountLogin", new
                {
                    Account = id,
                    Captcha = captchaToken,
                    Pasw = pass,
                    IsMobile = false
                }));
            if (loginResult == null)
                return null;

            int loginResultCode = (int?)loginResult["ResultCode"] ?? 0;
            if (loginResultCode == 0 || loginResultCode == 2)
            {
                SetLoginApiError(loginResult, TaiwanInteractiveLoginStage.SubmitPassword);
                return null;
            }

            // SendLogin performs a browser-side, cross-site session exchange.
            // Run it in WebView2 so its redirects and scripts can establish bfWebToken.
            this.InteractiveLoginFinalizationRequired = true;
            this.errmsg = null;
            return String.Empty;
        }

        private string GetInputValue(string html, string inputName)
        {
            Regex inputRegex = new Regex("<input\\b[^>]*>", RegexOptions.IgnoreCase);
            Regex nameRegex = new Regex("\\bname\\s*=\\s*[\"']" + Regex.Escape(inputName) + "[\"']", RegexOptions.IgnoreCase);
            Regex valueRegex = new Regex("\\bvalue\\s*=\\s*[\"']([^\"']*)[\"']", RegexOptions.IgnoreCase);

            foreach (Match inputMatch in inputRegex.Matches(html))
            {
                if (!nameRegex.IsMatch(inputMatch.Value))
                    continue;

                Match valueMatch = valueRegex.Match(inputMatch.Value);
                return valueMatch.Success ? WebUtility.HtmlDecode(valueMatch.Groups[1].Value) : null;
            }

            return null;
        }

        private string UploadJson(string url, object payload)
        {
            this.Headers.Set("User-Agent", userAgent);
            this.Headers.Set("Accept-Encoding", "identity");
            this.Headers.Set("Content-Type", "application/json");

            try
            {
                byte[] requestData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload));
                return Encoding.UTF8.GetString(base.UploadData(url, "POST", requestData));
            }
            finally
            {
                this.Headers.Remove("Content-Type");
            }
        }

        private JObject ParseLoginApiResponse(string response)
        {
            try
            {
                return JObject.Parse(response);
            }
            catch
            {
                this.errmsg = "LoginJsonParseFailed";
                return null;
            }
        }

        private bool IsRecaptchaRequired(JObject result)
        {
            if ((bool?)result.SelectToken("ResultData.IsRecaptcha") == true)
                return true;

            string message = (string)result["ResultMessage"];
            return !String.IsNullOrEmpty(message) &&
                (message.IndexOf("reCAPTCHA", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 message.Contains("我不是機器人"));
        }

        private void SetLoginApiError(JObject result, TaiwanInteractiveLoginStage stage)
        {
            if (IsRecaptchaRequired(result))
                RequireInteractiveLogin("Beanfun 要求完成 reCAPTCHA 驗證。", stage);
            else
                this.errmsg = (string)result["ResultMessage"] ?? "LoginApiError";
        }

        private void RequireInteractiveLogin(string message, TaiwanInteractiveLoginStage stage)
        {
            this.interactiveLoginStage = stage;
            this.InteractiveLoginRequired = true;
            this.errmsg = message;
        }

        public bool BeginQrCodeLogin()
        {
            this.webtoken = null;
            this.InteractiveLoginRequired = false;
            this.InteractiveLoginFinalizationRequired = false;
            this.InteractiveLoginUrl = null;
            this.interactiveLoginStage = TaiwanInteractiveLoginStage.None;
            this.interactiveRequestVerificationToken = null;
            this.errmsg = null;

            if (radval != "TW")
            {
                this.errmsg = "QR code login is currently available for Taiwan accounts only.";
                return false;
            }

            try
            {
                string skey = GetSessionkey();
                if (String.IsNullOrEmpty(skey))
                    return false;

                this.InteractiveLoginUrl =
                    "https://tw.newlogin.beanfun.com/login/qr_form.aspx?skey=" +
                    Uri.EscapeDataString(skey);
                this.InteractiveLoginFinalizationRequired = true;
                return true;
            }
            catch (Exception e)
            {
                this.errmsg = "QRCodeLoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                return false;
            }
        }

        public class QRCodeClass
        {
            public string skey;
            public string value;
            public string viewstate;
            public string eventvalidation;
            public Bitmap bitmap;
            public bool oldAppQRCode;
        }

        public QRCodeClass GetQRCodeValue(string skey, bool oldAppQRCode)
        {
            string response = this.DownloadString("https://tw.newlogin.beanfun.com/login/qr_form.aspx?skey=" + skey);
            SleepRandom();

            Regex regex = new Regex("id=\"__VIEWSTATE\" value=\"(.*)\" />");
            if (!regex.IsMatch(response))
            { this.errmsg = "LoginNoViewstate"; return null; }
            string viewstate = regex.Match(response).Groups[1].Value;

            regex = new Regex("id=\"__EVENTVALIDATION\" value=\"(.*)\" />");
            if (!regex.IsMatch(response))
            { this.errmsg = "LoginNoEventvalidation"; return null; }
            string eventvalidation = regex.Match(response).Groups[1].Value;

            //Thread.Sleep(3000);

            string value;
            string strEncryptData;
            Stream stream;
            if (oldAppQRCode)
            {
                string qrdata = this.DownloadString($"https://tw.newlogin.beanfun.com/generic_handlers/get_qrcodeData.ashx?skey={skey}&startGame=");
                regex = new Regex("\"strEncryptData\": \"(.*)\"}");
                if (!regex.IsMatch(qrdata))
                { this.errmsg = "LoginNoQrcodedata"; return null; }
                value = regex.Match(qrdata).Groups[1].Value;
                strEncryptData = Uri.UnescapeDataString(value);

                stream = this.OpenRead($"http://tw.newlogin.beanfun.com/qrhandler.ashx?u={value}");
            }
            else
            {
                regex = new Regex("\\$\\(\"#theQrCodeImg\"\\).attr\\(\"src\", \"../(.*)\" \\+ obj.strEncryptData\\);");
                if (!regex.IsMatch(response))
                { this.errmsg = "LoginNoHash"; return null; }
                value = regex.Match(response).Groups[1].Value;

                response = this.DownloadString($"https://tw.newlogin.beanfun.com/generic_handlers/get_qrcodeData.ashx?skey={skey}");
                SleepRandom();
                //regex = new Regex("\"strEncryptData\": \"(.*)\"}");
                //if (!regex.IsMatch(response))
                //{ this.errmsg = "LoginIntResultError"; return null; }

                //strEncryptData = regex.Match(response).Groups[1].Value;
                var definitions = new { intResult = "", strResult = "", strEncryptData = "", strEncryptBCDOData = "" };
                var json = JsonConvert.DeserializeAnonymousType(response, definitions);
                strEncryptData = json.strEncryptData;

                stream = this.OpenRead($"https://tw.newlogin.beanfun.com/{value}{strEncryptData}");
            }

            QRCodeClass res = new QRCodeClass();
            res.skey = skey;
            res.viewstate = viewstate;
            res.eventvalidation = eventvalidation;
            res.value = strEncryptData;
            res.bitmap = new Bitmap(stream);
            res.oldAppQRCode = oldAppQRCode;

            return res;
        }

        private string QRCodeLogin(QRCodeClass qrcodeclass)
        {
            try
            {
                string skey = qrcodeclass.skey;

                this.Headers.Set("Referer", @"https://tw.newlogin.beanfun.com/login/qr_form.aspx?skey=" + skey);
                this.redirect = false;
                byte[] tmp2 = this.DownloadData("https://tw.newlogin.beanfun.com/login/qr_step2.aspx?skey=" + skey);
                this.redirect = true;
                string response2 = Encoding.UTF8.GetString(tmp2);
                SleepRandom();

                Debug.Write(response2);
                Regex regex2 = new Regex("akey=(.*)&authkey");
                if (!regex2.IsMatch(response2))
                { this.errmsg = "AKeyParseFailed"; return null; }
                string akey = regex2.Match(response2).Groups[1].Value;

                regex2 = new Regex("authkey=(.*)&");
                if (!regex2.IsMatch(response2))
                { this.errmsg = "authkeyParseFailed"; return null; }
                string authkey = regex2.Match(response2).Groups[1].Value;
                Debug.WriteLine(authkey);
                string test = this.DownloadString("https://tw.newlogin.beanfun.com/login/final_step.aspx?akey=" + akey + "&authkey=" + authkey + "&bfapp=1");
                return akey;
            }
            catch (Exception e)
            {
                this.errmsg = "LoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                return null;
            }
        }

        public int QRCodeCheckLoginStatus(QRCodeClass qrcodeclass)
        {
            try
            {
                string skey = qrcodeclass.skey;
                string result;
                this.Headers.Set("Referer", @"https://tw.newlogin.beanfun.com/login/qr_form.aspx?skey=" + skey);

                NameValueCollection payload = new NameValueCollection();
                payload.Add(qrcodeclass.oldAppQRCode ? "data" : "status", qrcodeclass.value);
                //Debug.WriteLine(qrcodeclass.value);

                string response = Encoding.UTF8.GetString(this.UploadValues(qrcodeclass.oldAppQRCode ? "https://tw.bfapp.beanfun.com/api/Check/CheckLoginStatus" : "https://tw.newlogin.beanfun.com/generic_handlers/CheckLoginStatus.ashx", payload));
                SleepRandom();

                JObject jsonData;
                try { jsonData = JObject.Parse(response); }
                catch { this.errmsg = "LoginJsonParseFailed"; return -1; }

                result = (string)jsonData["ResultMessage"];
                Debug.WriteLine(result);
                if (result == "Failed")
                    return 0;
                else if (result == "Token Expired")
                {
                    //this.errmsg = "登入逾時，請重新取得QRCode";
                    return -2;
                }
                else if (result == "Success")
                    return 1;
                else
                {
                    this.errmsg = response;
                    return -1;
                }
            }
            catch (Exception e)
            {
                this.errmsg = "Network Error on QRCode checking login status\n\n" + e.Message + "\n" + e.StackTrace;
            }

            return -1;
        }

        public string GetSessionkey()
        {
            if (radval == "TW")
            {
                string response = this.DownloadString("https://tw.beanfun.com/beanfun_block/bflogin/default.aspx?service=999999_T0");
                //this.DownloadString(this.ResponseHeaders["Location"]);
                //this.DownloadString(this.ResponseHeaders["Location"]);
                //response = this.ResponseHeaders["Location"];
                response = this.ResponseUri.ToString();
                SleepRandom();

                if (response == null)
                { this.errmsg = "LoginNoResponse"; return null; }
                Match skeyMatch = Regex.Match(
                    this.ResponseUri.Query,
                    "(?:^|[?&])(?:skey|pSKey)=([^&]+)",
                    RegexOptions.IgnoreCase);
                if (!skeyMatch.Success)
                { this.errmsg = "LoginNoSkey"; return null; }
                return Uri.UnescapeDataString(skeyMatch.Groups[1].Value);
            }
            else
            {
                string response = this.DownloadString("https://bfweb.hk.beanfun.com/beanfun_block/bflogin/default.aspx?service=999999_T0");
                if (response == null)
                { this.errmsg = "LoginNoResponse"; return null; }
                Regex regex = new Regex("<span id=\"ctl00_ContentPlaceHolder1_lblOtp1\">(.*)</span>");
                if (!regex.IsMatch(response))
                { this.errmsg = "LoginNoOTP1"; return null; }
                return regex.Match(response).Groups[1].Value;
            }
        }

        public void Login(string id, string pass, QRCodeClass qrcodeClass = null, string service_code = "610074", string service_region = "T9")
        {
            this.webtoken = null;
            this.InteractiveLoginRequired = false;
            this.InteractiveLoginFinalizationRequired = false;
            this.InteractiveLoginUrl = null;
            this.interactiveLoginStage = TaiwanInteractiveLoginStage.None;
            this.interactiveRequestVerificationToken = null;
            try
            {
                string response = null;
                string skey = null;
                string akey = null;
                //if (loginMethod == (int)LoginMethod.QRCode)
                //{
                //    skey = qrcodeClass.skey;
                //}
                //else
                //{
                //    skey = GetSessionkey();
                //}
                Debug.WriteLine("GetSessionkey");
                skey = GetSessionkey();
                if (skey == null)
                    return;

                //switch (loginMethod)
                //{
                //    case (int)LoginMethod.Regular:
                //        akey = RegularLogin(id, pass, skey);
                //        break;
                //    case (int)LoginMethod.QRCode:
                //        akey = QRCodeLogin(qrcodeClass);
                //        break;
                //    default:
                //        this.errmsg = "LoginNoMethod";
                //        return;
                //}
                Debug.WriteLine("RegularLogin");
                akey = RegularLogin(id, pass, skey);
                if (akey == null)
                    return;

                if (radval == "TW" && this.InteractiveLoginFinalizationRequired)
                    return;

                string host;
                if (radval == "TW")
                    host = "tw.beanfun.com";
                else
                    host = "bfweb.hk.beanfun.com";

                Debug.WriteLine("skey : " + skey);
                Debug.WriteLine("akey : " + akey);

                if (radval != "TW")
                {
                    NameValueCollection payload = new NameValueCollection();
                    payload.Add("SessionKey", skey);
                    payload.Add("AuthKey", akey);
                    payload.Add("ServiceCode", "");
                    payload.Add("ServiceRegion", "");
                    payload.Add("ServiceAccountSN", "0");
                    response = this.UploadString($"https://{host}/beanfun_block/bflogin/return.aspx", payload);
                    SleepRandom();

                    Debug.WriteLine(response);
                    response = this.DownloadString($"https://{host}/{this.ResponseHeaders["Location"]}");
                    SleepRandom();

                    Debug.WriteLine(response);
                    Debug.WriteLine(this.ResponseHeaders);
                }

                this.webtoken = this.GetCookie("bfWebToken");
                if (String.IsNullOrEmpty(this.webtoken))
                { this.errmsg = "LoginNoWebtoken"; return; }

                Debug.Write("GetAccounts");
                GetAccounts(service_code, service_region, false);
            }
            catch (Exception e)
            {
                if (e is WebException)
                {
                    this.errmsg = "網路連線錯誤，請檢查官方網站連線是否正常。" + e.Message;
                }
                else
                {
                    this.errmsg = "LoginUnknown\n\n" + e.Message + "\n" + e.StackTrace;
                }
                return;
            }
        }

        public void Logout()
        {
            string response = this.DownloadString("https://tw.beanfun.com/generic_handlers/remove_bflogin_session.ashx");
            //response = this.DownloadString("https://tw.newlogin.beanfun.com/logout.aspx?service=999999_T0");
            NameValueCollection payload = new NameValueCollection();
            payload.Add("web_token", "1");
            this.UploadValues("https://tw.newlogin.beanfun.com/generic_handlers/erase_token.ashx", payload);
        }

        public void SleepRandom()
        {
            Random random = new Random();
            int ms = random.Next(1, 100);
            Debug.WriteLine("SleepRandom : " + ms.ToString());
            Sleep.SleepTime += ms;
            Thread.Sleep(ms);
        }

    }

    public static class Sleep
    {
        public static int SleepTime { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Specialized;
using System.IO;
using System.Text.RegularExpressions;


namespace BeanfunLogin
{
    public partial class BeanfunClient : WebClient
    {
        public enum KeepAliveStatus
        {
            Alive,
            LoggedOut,
            NetworkError
        }

        private System.Net.CookieContainer CookieContainer;
        private Uri ResponseUri;
        public string errmsg;
        private string webtoken;
        public List<AccountList> accountList;
        bool redirect;
        private const string userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.36";

        public class AccountList
        {
            public string sacc;
            public string sotp;
            public string sname;
            public string screatetime;

            public AccountList()
            { this.sacc = null; this.sotp = null; this.sname = null; this.screatetime = null; }
            public AccountList(string sacc, string sotp, string sname, string screatetime = null)
            { this.sacc = sacc; this.sotp = sotp; this.sname = sname; this.screatetime = screatetime; }
        }

        public BeanfunClient()
        {
            this.redirect = true;
            this.CookieContainer = new System.Net.CookieContainer();
            this.Headers.Set("User-Agent", userAgent);
            this.Headers.Set("Accept-Encoding", "identity");
            this.Encoding = Encoding.UTF8;
            this.ResponseUri = null;
            this.errmsg = null;
            this.webtoken = null;
            this.accountList = new List<AccountList>();
        }

        public string DownloadString(string Uri, Encoding Encoding)
        {
            var ret = (Encoding.GetString(base.DownloadData(Uri)));
            this.Headers.Set("Accept-Encoding", "identity");
            return ret;
        }

        public string DownloadString(string Uri)
        {
            this.Headers.Set("User-Agent", userAgent);
            this.Headers.Set("Accept-Encoding", "identity");
            var ret = base.DownloadString(Uri);
            return ret;
        }

        public byte[] UploadValues(string skey, NameValueCollection payload)
        {
            this.Headers.Set("User-Agent", userAgent);
            this.Headers.Set("Accept-Encoding", "identity");
            return base.UploadValues(skey, payload);
        }

        public string UploadString(string skey, NameValueCollection payload)
        {
            this.Headers.Set("User-Agent", userAgent);
            this.Headers.Set("Accept-Encoding", "identity");
            return Encoding.UTF8.GetString(base.UploadValues(skey, payload));
        }

        protected override WebRequest GetWebRequest(Uri address)
        {
            WebRequest webRequest = base.GetWebRequest(address);
            HttpWebRequest request2 = webRequest as HttpWebRequest;

            if (request2 != null)
            {
                request2.CookieContainer = this.CookieContainer;
                request2.AllowAutoRedirect = this.redirect;
            }
            return webRequest;
        }

        protected override WebResponse GetWebResponse(WebRequest request)
        {
            WebResponse webResponse = base.GetWebResponse(request);
            this.ResponseUri = webResponse.ResponseUri;
            return webResponse;
        }

        private string GetCookie(string cookieName)
        {
            foreach (Cookie cookie in this.CookieContainer.GetCookies(new Uri("https://" + (radval == "TW" ? "tw" : "bfweb.hk") + ".beanfun.com/")))
            {
                if (cookie.Name == cookieName)
                {
                    return cookie.Value;
                }
            }
            return null;
        }

        public CookieCollection GetCookiesForUri(Uri uri)
        {
            return this.CookieContainer.GetCookies(uri);
        }

        public void ImportCookie(Cookie cookie)
        {
            this.CookieContainer.Add(cookie);
        }

        public bool CompleteInteractiveLogin()
        {
            this.webtoken = this.GetCookie("bfWebToken");
            if (String.IsNullOrEmpty(this.webtoken))
            {
                this.errmsg = "LoginNoWebtoken";
                return false;
            }

            this.InteractiveLoginRequired = false;
            this.InteractiveLoginFinalizationRequired = false;
            this.errmsg = null;
            return true;
        }

        private string GetCurrentTime(int method = 0)
        {
            DateTime date = DateTime.Now;
            switch (method)
            {
                case 1:
                    return (date.Year - 1900).ToString() + (date.Month - 1).ToString() + date.ToString("ddHHmmssfff");
                case 2:
                    return date.Year.ToString() + (date.Month - 1).ToString() + date.ToString("ddHHmmssfff");
                default:
                    return date.ToString("yyyyMMddHHmmss.fff");
            }
        }

        public KeepAliveStatus KeepAlive()
        {
            if (String.IsNullOrEmpty(this.webtoken))
                return KeepAliveStatus.LoggedOut;

            string host = radval == "TW" ? "tw.beanfun.com" : "bfweb.hk.beanfun.com";
            string url = $"https://{host}/beanfun_block/generic_handlers/echo_token.ashx?webtoken=1&d={Environment.TickCount}";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.CookieContainer = this.CookieContainer;
                request.UserAgent = userAgent;
                request.AllowAutoRedirect = true;
                request.Timeout = 15000;
                request.ReadWriteTimeout = 15000;

                string responseText;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    responseText = reader.ReadToEnd();

                Debug.WriteLine(GetCurrentTime() + " @ " + responseText);
                Match resultCode = Regex.Match(
                    responseText,
                    @"ResultCode\s*:\s*(\d+)",
                    RegexOptions.IgnoreCase);

                if (resultCode.Success && resultCode.Groups[1].Value == "1")
                    return KeepAliveStatus.Alive;

                if ((resultCode.Success && resultCode.Groups[1].Value == "0") ||
                    responseText.IndexOf("logged out", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return KeepAliveStatus.LoggedOut;
                }

                return KeepAliveStatus.NetworkError;
            }
            catch (WebException e)
            {
                Debug.WriteLine("Beanfun keep-alive failed: " + e.Message);
                return KeepAliveStatus.NetworkError;
            }
        }

        public void InvalidateSession()
        {
            this.webtoken = null;
            this.accountList.Clear();
            this.errmsg = "LoginSessionExpired";
        }

        public void Ping()
        {
            KeepAlive();
        }

    }
}

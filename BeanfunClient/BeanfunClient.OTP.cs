using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;
using Newtonsoft.Json;

namespace BeanfunLogin
{
    public partial class BeanfunClient : WebClient
    {
        // Values expected by the current Game Manager web-start protocol.
        private const string GameManagerVersion = "1.5.0.2";
        private const string GameManagerHash = "dfd568a69d87abcd8f4a93d1a4481ebb57712d1d28ab0b6fc018fcf140101e06";
        private const string GameManagerArchitecture = "x64";
        private const string MabinogiServiceCode = "600309";
        private const string MabinogiServiceRegion = "A2";

        private static readonly string[] LaunchDataTables =
        {
            "bac987d65e432f10",
            "3bc4d5e6f2a79108",
            "cdbeaf9012456378",
            "4e6fb81a3c5d7092"
        };

        private string DecodeLaunchTicket(string launchData)
        {
            if (String.IsNullOrEmpty(launchData))
                return null;

            int selector = Convert.ToInt32(launchData[0].ToString(), 16);
            string table = LaunchDataTables[selector % LaunchDataTables.Length];
            StringBuilder normalized = new StringBuilder(launchData.Length - 1);
            for (int i = 1; i < launchData.Length; i++)
            {
                int index = table.IndexOf(launchData[i]);
                if (index < 0)
                    return null;
                normalized.Append(index.ToString("x"));
            }

            int keyOffset = selector + 1;
            if (normalized.Length < keyOffset + 8)
                return null;

            string key = normalized.ToString(keyOffset, 8);
            string cipherHex = normalized.ToString(0, keyOffset) + normalized.ToString(keyOffset + 8, normalized.Length - keyOffset - 8);
            string plaintext = DecryptDES(cipherHex, key);
            if (plaintext == null)
                return null;

            Match ticket = Regex.Match(plaintext, "(?:^|&)LaunchTicket=([^&;]+)");
            return ticket.Success && Regex.IsMatch(ticket.Groups[1].Value, "^[0-9a-fA-F]{64}$")
                ? ticket.Groups[1].Value
                : null;
        }

        private bool TryGetLaunchHandoff(string response, out string sn, out string launchData)
        {
            sn = null;
            launchData = null;
            Match block = Regex.Match(response, @"var\s+m_objData\s*=\s*\{(.*?)\}", RegexOptions.Singleline);
            if (!block.Success)
                return false;

            Match snMatch = Regex.Match(block.Groups[1].Value, "\\\"sn\\\"\\s*:\\s*\\\"([^\\\"]*)\\\"");
            Match dataMatch = Regex.Match(block.Groups[1].Value, "\\\"data\\\"\\s*:\\s*\\\"([^\\\"]*)\\\"");
            if (!snMatch.Success || !dataMatch.Success || String.IsNullOrEmpty(snMatch.Groups[1].Value) || String.IsNullOrEmpty(dataMatch.Groups[1].Value))
                return false;

            sn = snMatch.Groups[1].Value;
            launchData = dataMatch.Groups[1].Value;
            return true;
        }

        // Decrypt OTP.
        private string DecryptDES(string hexString, string key)
        {
            try
            {
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                des.Mode = CipherMode.ECB;
                des.Padding = PaddingMode.None;
                des.Key = Encoding.ASCII.GetBytes(key);
                byte[] s = new byte[hexString.Length / 2];
                int j = 0;
                for (int i = 0; i < hexString.Length / 2; i++)
                {
                    s[i] = Byte.Parse(hexString[j].ToString() + hexString[j + 1].ToString(), System.Globalization.NumberStyles.HexNumber);
                    j += 2;
                }
                ICryptoTransform desencrypt = des.CreateDecryptor();
                return Encoding.ASCII.GetString(desencrypt.TransformFinalBlock(s, 0, s.Length));
            }
            catch (Exception e)
            {
                this.errmsg = "DecryptDESError\n\n" + e.Message + "\n" + e.StackTrace;
                return null;
            }
        }

        public string GetOTP(AccountList acc, string service_code = "610074", string service_region = "T9")
        {
            string host;
            string loginHost;
            if (radval == "TW")
            {
                host = "tw.beanfun.com";
                loginHost = "tw.newlogin.beanfun.com";
            }
            else
            {
                host = "bfweb.hk.beanfun.com";
                loginHost = "login.hk.beanfun.com";
            }
            try
            {
                string response = this.DownloadString($"https://{host}/beanfun_block/game_zone/game_start_step2.aspx?service_code=" + service_code + "&service_region=" + service_region + "&sotp=" + acc.sotp + "&dt=" + GetCurrentTime(2), Encoding.UTF8);
                SleepRandom();

                if (response == "")
                { this.errmsg = "OTPNoResponse"; return null; }

                string launchSn = null;
                string launchData = null;
                // Mabinogi's handoff contains legacy parameters rather than a LaunchTicket.
                // It must remain on get_webstart_otp.ashx despite having m_objData.
                bool isMabinogi = service_code == MabinogiServiceCode && service_region == MabinogiServiceRegion;
                bool useOtpV2 = !isMabinogi && TryGetLaunchHandoff(response, out launchSn, out launchData);

                Regex regex = new Regex("GetResultByLongPolling&key=(.*)\"");
                if (!regex.IsMatch(response))
                { this.errmsg = "OTPNoLongPollingKey"; return null; }
                string longPollingKey = regex.Match(response).Groups[1].Value;
                if (acc.screatetime == null)
                {
                    regex = new Regex("ServiceAccountCreateTime: \"([^\"]+)\"");
                    if (!regex.IsMatch(response))
                    { this.errmsg = "OTPNoCreateTime"; return null; }
                    acc.screatetime = regex.Match(response).Groups[1].Value;
                }
                response = this.DownloadString($"https://{loginHost}/generic_handlers/get_cookies.ashx", Encoding.UTF8);
                SleepRandom();

                regex = new Regex("var m_strSecretCode = '(.*)';");
                if (!regex.IsMatch(response))
                { this.errmsg = "OTPNoSecretCode"; return null; }
                string secretCode = regex.Match(response).Groups[1].Value;
                string otpSecretCode = secretCode;
                if (isMabinogi)
                {
                    // Step 5 is served by the portal, so it validates its own cookie rather
                    // than the m_strSecretCode returned by the newlogin host.
                    otpSecretCode = GetCookie("bfSecretCode");
                    if (String.IsNullOrEmpty(otpSecretCode))
                    { this.errmsg = "OTPNoSecretCode"; return null; }
                }

                NameValueCollection payload = new NameValueCollection();
                //payload.Add("service_code", service_code);
                //payload.Add("service_region", service_region);
                //payload.Add("service_account_id", acc.sacc);
                //payload.Add("service_sotp", acc.sotp);
                //payload.Add("service_display_name", acc.sname);
                //payload.Add("service_create_time", acc.screatetime);

                payload.Add("service_code", service_code);
                payload.Add("service_region", service_region);
                payload.Add("service_account_id", acc.sacc);
                payload.Add("sotp", acc.sotp);
                payload.Add("service_account_display_name", acc.sname);
                payload.Add("service_account_create_time", acc.screatetime);

                // testing...
                System.Net.ServicePointManager.Expect100Continue = false;
                this.UploadValues($"https://{host}/beanfun_block/generic_handlers/record_service_start.ashx", payload);
                response = this.DownloadString($"https://{host}/generic_handlers/get_result.ashx?meth=GetResultByLongPolling&key=" + longPollingKey + "&_=" + GetCurrentTime());
                SleepRandom();
                //Thread.Sleep(5000);
                //Debug.WriteLine(Environment.TickCount);
                //response = this.DownloadString($"http://{host}/beanfun_block/generic_handlers/get_webstart_otp.ashx?SN=" + longPollingKey + "&WebToken=" + this.webtoken + "&SecretCode=" + secretCode + "&ppppp=1F552AEAFF976018F942B13690C990F60ED01510DDF89165F1658CCE7BC21DBA&ServiceCode=" + service_code + "&ServiceRegion=" + service_region + "&ServiceAccount=" + acc.sacc + "&CreateTime=" + acc.screatetime.Replace(" ", "%20") + "&d=" + Environment.TickCount);
                if (useOtpV2)
                {
                    string launchTicket = DecodeLaunchTicket(launchData);
                    if (launchTicket == null)
                    { this.errmsg = "OTPNoLaunchTicket"; return null; }

                    string payloadJson = JsonConvert.SerializeObject(new
                    {
                        SN = launchSn,
                        LaunchTicket = launchTicket,
                        CV = GameManagerVersion,
                        Hash = GameManagerHash,
                        arch = GameManagerArchitecture
                    });
                    this.Headers[HttpRequestHeader.ContentType] = "application/json";
                    response = base.UploadString($"https://{host}/beanfun_block/generic_handlers/get_webstart_otp_v2.ashx", "POST", payloadJson);

                    var v2Response = JsonConvert.DeserializeAnonymousType(response, new { result = 0, data = "", message = "" });
                    if (v2Response == null || v2Response.result != 1 || String.IsNullOrEmpty(v2Response.data))
                    { this.errmsg = v2Response?.message ?? "OTPNoResponse"; return null; }
                    response = v2Response.data;
                }
                else
                {
                    response = this.DownloadString($"https://{host}/beanfun_block/generic_handlers/get_webstart_otp.ashx?SN={longPollingKey}&WebToken={this.webtoken}&SecretCode={otpSecretCode}&ppppp=1F552AEAFF976018F942B13690C990F60ED01510DDF89165F1658CCE7BC21DBA&ServiceCode={service_code}&ServiceRegion={service_region}&ServiceAccount={acc.sacc}&CreateTime={acc.screatetime.Replace(" ", "%20")}&d={Environment.TickCount}");
                    response = response.Substring(2);
                }
                SleepRandom();

                string key = response.Substring(0, 8);
                string plain = response.Substring(8);
                string otp = DecryptDES(plain, key);
                if (otp != null)
                    this.errmsg = null;

                return otp;
            }
            catch (Exception e)
            {
                this.errmsg = "獲取密碼失敗，請嘗試重新登入。\n\n" + e.Message + "\n" + e.StackTrace;
                return null;
            }
        }

    }
}

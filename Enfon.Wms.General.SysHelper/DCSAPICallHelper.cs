using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Enfon.Wms.General.SysHelper
{
    public class DCSAPICallHelper
    {
        private static string ApplicationId = "app_0000000000001792";//系统的appid
        private static string Credential = "VVuAK^QD@XxIL^5bJT3Yut8kv6xwdoMe-x-YkKuCtsm(VcHvX*j1402566515941";//系统的token
        private static string AuthenticationUrl = "http://w3cloud.huawei.com/umws4login/services/Authentication";//管控平台认证服务地址

        //DCS测试路径
        //private static string AuthenticationUrl = "http://w3cloud-beta.huawei.com/umws4login/services/Authentication";//管控平台认证服务地址
        //private static string Credential = "q[3u*Vz@vvte$5zu6I^ghV4yw6g+43nSR>Nh*kMvwrX$(C5p+Vh1389772900131";//系统的token


        /// <summary>
        /// DCS系统API调用主入口
        /// </summary>
        /// <param name="dicParam">参数对象</param>
        /// <returns></returns>
        public static Dictionary<string, string> DCSAPICall(string[] sysParam, Dictionary<string, object> dicParam)
        {
            try
            {
                Dictionary<string, string> dictData = new Dictionary<string, string>();
                dictData = GetParams(CreateUrlDone(sysParam, dicParam));
                return dictData;
            }
            catch (Exception ex)
            {
                return new Dictionary<string, string>()
                {
                    { "isSuccess","false"},
                    { "exMessage",ex.Message }
                };
            }
        }

        private static string CreateUrlDone(string[] sysParam, Dictionary<string, object> dicParam)
        {
            //正式环境接口地址
            string dfURL = "http://supply-dcs.huawei.com/dcs/whm/service/DESService";
            string env = "pro";

            //测试环境接口地址
            //string dfURL = "http://w3cloudnkg-uat3.huawei.com/dcs/whm/service/DESService";
            //string env = "nkguat3";

            string appName = "DES";//项目名称
            string contextRoot = "dcswhmservice";//子项目
            string subServiceID = "";//服务子项目ID
            string module = sysParam[0];//模块名
            string methodName = sysParam[1];//方法名
            try
            {
                string Basictoken = GetBasicToken();
                System.Text.StringBuilder sendSoapMessageSB = new System.Text.StringBuilder(3000);
                int time_stamp = (int)(DateTime.Now.Ticks / 1000);
                string xml = "";

                sendSoapMessageSB.Append("<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">");
                sendSoapMessageSB.Append("<soapenv:Header>");
                sendSoapMessageSB.Append("<wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" soapenv:actor=\"http://schemas.xmlsoap.org/soap/actor/next\" soapenv:mustUnderstand=\"1\">");
                sendSoapMessageSB.Append("<wsse:UsernameToken xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\" Id=\"unt_20\">");
                sendSoapMessageSB.Append("<wsse:Username xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" xsi:type=\"soapenc:string\">" + ApplicationId + "</wsse:Username>");
                sendSoapMessageSB.Append("<wsse:Password xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\" xsi:type=\"soapenc:string\">" + Basictoken + "</wsse:Password>");
                sendSoapMessageSB.Append("</wsse:UsernameToken>");
                sendSoapMessageSB.Append("</wsse:Security>");
                sendSoapMessageSB.Append("<wsa:To xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:wsa=\"http://www.w3.org/2005/08/addressing\" soapenv:actor=\"http://schemas.xmlsoap.org/soap/actor/next\" soapenv:mustUnderstand=\"0\" xsi:type=\"soapenc:string\">" + dfURL + "</wsa:To>");
                sendSoapMessageSB.Append("<wsa:MessageID xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:wsa=\"http://www.w3.org/2005/08/addressing\" soapenv:actor=\"http://schemas.xmlsoap.org/soap/actor/next\" soapenv:mustUnderstand=\"0\" xsi:type=\"soapenc:string\">urn:uuid:main" + time_stamp + "</wsa:MessageID>");
                sendSoapMessageSB.Append("<wsa:Action xmlns:soapenc=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:wsa=\"http://www.w3.org/2005/08/addressing\" soapenv:actor=\"http://schemas.xmlsoap.org/soap/actor/next\" soapenv:mustUnderstand=\"0\" xsi:type=\"soapenc:string\">http://" + contextRoot + ".framework.wpf.common.it.huawei.com/DESService/executeToken_NoTrans_NoEncryptRequest</wsa:Action>");
                sendSoapMessageSB.Append("</soapenv:Header>");

                sendSoapMessageSB.Append("<soapenv:Body>");

                sendSoapMessageSB.Append("<ns1:executeToken_NoTrans_NoEncrypt xmlns:ns1=\"http://" + contextRoot + ".framework.wpf.common.it.huawei.com\" soapenv:encodingStyle=\"http://schemas.xmlsoap.org/soap/encoding/\">");
                sendSoapMessageSB.Append("<module xsi:type=\"xsd:string\">" + module + "</module>");
                sendSoapMessageSB.Append("<methodName xsi:type=\"xsd:string\">" + methodName + "</methodName>");

                xml = getWPFXML(ApplicationId, appName, subServiceID, env, dicParam);

                sendSoapMessageSB.Append("<xml xsi:type=\"xsd:string\">" + xml + "</xml>");
                sendSoapMessageSB.Append("</ns1:executeToken_NoTrans_NoEncrypt>");
                sendSoapMessageSB.Append("</soapenv:Body>");

                sendSoapMessageSB.Append("</soapenv:Envelope>");
                string sendrXML = sendSoapMessageSB.ToString();
                Uri url = new Uri(dfURL);
                string ResultData = "";
                System.Net.WebRequest request = (System.Net.WebRequest)System.Net.WebRequest.Create(url);
                request.Method = "POST";
                request.ContentType = "text/xml; charset=utf-8";
                //request.Headers.Add(@"Accept-Encoding: gzip, deflate");
                // Create a byte array of the data we want to send
                byte[] byteData = UTF8Encoding.UTF8.GetBytes(sendSoapMessageSB.ToString());

                // Set the content length in the request headers
                request.ContentLength = byteData.Length;

                // Write data
                using (Stream postStream = request.GetRequestStream())
                {
                    postStream.Write(byteData, 0, byteData.Length);
                }

                //
                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    StreamReader reader = new StreamReader(response.GetResponseStream());
                    ResultData = reader.ReadToEnd();
                }

                //LoginService ("获取到的数据流ResultData：", ResultData + "\n", DateTime.Now);
                return ResultData;
            }
            catch (WebException ex)
            {
                WriteTextLog("CreateUrlDone", ex.Message + "\n", DateTime.Now);
                return HandleWebException(ex);
            }
            //catch (Exception e)
            //{
            //    WriteTextLog("CreateUrlDone", e.Message + "\n", DateTime.Now);
            //    return e.Message;
            //}
        }

        private static string getWPFXML(string appID, string appName, string subAPPID, string env, Dictionary<string, object> dictData)
        {

            string xml = "<![CDATA[<message>\n" +
                  "<map>\n" +
                  "<item>\n" +
                  "<key>INFO</key>\n" +
                  "<value>\n" +
                  "<message>\n" +
                  "<map>\n" +
                  "<item>\n" +
                  "<key>TRACELOGID</key>\n" +
                  "<value>ant_1821307461690522</value>\n" +
                  "</item>\n" +
                  "<item>\n" +
                  "<key>USERID</key>\n" +
                  "<value>" + appID + "</value>\n" +
                  "</item>\n" +
                  "<item>\n" +
                  "<key>LANG</key>\n" +
                  "<value>en</value>\n" +
                  "</item>\n" +
                  "<item>\n" +
                  "<key>APPID</key>\n" +
                  "<value>" + appID + "</value>\n" +
                  "</item>\n" +
                  "<item>\n" +
                  "<key>SUBAPPID</key>\n" +
                  "<value>" + subAPPID + "</value>\n" +
                  "</item>\n <item>\n"
                  + "<key>ENV</key>\n"
                  + "<value>"
                  + env
                  + "</value>\n"
                  + "</item>\n"
                  + "<item>\n"
                  + "<key>APPNAME</key>\n"
                  + "<value>"
                  + appName
                  + "</value>\n"
                  + "</item>\n" +
                  "</map>\n" +
                  "</message>\n" +
                  "</value>\n" +
                  "</item>\n" +
                  "<item>\n" +
                  "<key>BO</key>\n" +
                  "<value>\n" +
                  "<message>\n" +
                  "<map>\n";
            if (dictData.Count > 0)
            {
                foreach (string le in dictData.Keys.ToList())
                {
                    xml += "<item><key>" + le + "</key>\n" + "<value>" + dictData[le].ToString() + "</value>\n</item>\n";
                }

            }

            xml = xml +
            "          </map>\n" +
            "        </message>\n" +
            "      </value>\n" +
            "    </item>\n" +
            "  </map>\n" +
            "</message>]]>";
            return xml;

        }

        private static Dictionary<string, string> GetParams(string ResultData)
        {
            WriteTextLog("GetParams", ResultData + "\n", DateTime.Now);
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            doc.LoadXml(ResultData);
            //System.Xml.XmlNode xn= doc.GetElementById("return").ChildNodes[0];
            string returnMsg = doc.GetElementsByTagName("return")[0].InnerText;
            WriteTextLog("GetElementsByTagName", returnMsg + "\n", DateTime.Now);
            System.Xml.XmlDocument docReturn = new System.Xml.XmlDocument();
            docReturn.LoadXml(returnMsg);
            Dictionary<string, string> dic = new Dictionary<string, string>();
            foreach (System.Xml.XmlNode nodes in docReturn.GetElementsByTagName("map")[1].ChildNodes)
            {
                dic.Add(nodes.FirstChild.InnerText, nodes.LastChild.InnerText);
            }
            return dic;
        }

        /// <summary>
        /// 动态 Token 
        /// </summary>
        /// <returns></returns>
        private static string GetBasicToken()
        {
            string token = string.Empty;
            StringBuilder sb = new StringBuilder();

            byte[] data = Encoding.UTF8.GetBytes(Credential);
            string credential = Convert.ToBase64String(data, 0, data.Length);

            sb.Append("<soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:ser=\"http://service.um.soa.it.huawei.com\">");
            sb.Append("<soapenv:Header/>");
            sb.Append("<soapenv:Body>");
            sb.Append("<ser:getTokenByAppCredential>");
            sb.Append("<applicationId>" + ApplicationId + "</applicationId>");
            sb.Append("<credential>" + credential + "</credential>");
            sb.Append("<userId></userId>");
            sb.Append("<ip></ip>");
            sb.Append("<attrsMap2Str></attrsMap2Str>");
            sb.Append("</ser:getTokenByAppCredential>");
            sb.Append("</soapenv:Body>");
            sb.Append("</soapenv:Envelope>");
            try
            {
                HttpWebRequest request = WebRequest.Create(AuthenticationUrl) as HttpWebRequest;
                request.Method = "POST";

                //request.Headers.Add("SOAPAction", "http://service.um.soa.it.huawei.com/getTokenByAppCredential");
                request.Headers.Add("SOAPAction", "getTokenByAppCredential");
                request.ContentType = "text/xml; charset=utf-8";
                request.Credentials = CredentialCache.DefaultCredentials;
                request.Timeout = 30000;

                byte[] paramBytes = Encoding.UTF8.GetBytes(sb.ToString());
                request.ContentLength = paramBytes.Length;
                using (Stream requestStream = request.GetRequestStream())
                {
                    requestStream.Write(paramBytes, 0, paramBytes.Length);
                }

                HttpWebResponse response;
                string content = string.Empty;
                response = request.GetResponse() as HttpWebResponse;
                using (Stream s = response.GetResponseStream())
                {
                    using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                    {
                        content = sr.ReadToEnd();
                    }
                }

                int IndexofA = content.IndexOf("<getTokenByAppCredentialReturn>");
                int IndexofB = content.IndexOf("</getTokenByAppCredentialReturn>");
                token = content.Substring(IndexofA + 31, IndexofB - IndexofA - 31);
            }
            catch (WebException ex)
            {
                WriteTextLog("GetBasicToken", ex.Message + "\n", DateTime.Now);
                return HandleWebException(ex);
            }
            return token;
        }

        /// <summary>
        /// 处理 WebException
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static string HandleWebException(WebException ex)
        {
            HttpWebResponse response = ex.Response as HttpWebResponse;
            using (Stream s = response.GetResponseStream())
            {
                using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                {
                    string errTxt = "WebException: " + sr.ReadToEnd();
                    return errTxt;
                }
            }
        }

        /// <summary>
        /// 写入调试日志
        /// </summary>
        /// <param name="strLog">日志信息</param>
        public static void WriteTextLog(string action, string strMessage, DateTime time)
        {
            try
            {
                string sFilePath = "..\\EnfonProgram\\WMS日志\\" + DateTime.Now.ToString("yyyyMM");
                string sFileName = DateTime.Now.ToString("dd") + "日.log";
                sFileName = sFilePath + "\\" + sFileName; //文件的绝对路径
                if (!Directory.Exists(sFilePath))//验证路径是否存在
                {
                    Directory.CreateDirectory(sFilePath);
                    //不存在则创建
                }
                FileStream fs;
                StreamWriter sw;
                if (System.IO.File.Exists(sFileName))
                //验证文件是否存在，有则追加，无则创建
                {
                    fs = new FileStream(sFileName, FileMode.Append, FileAccess.Write);
                }
                else
                {
                    fs = new FileStream(sFileName, FileMode.Create, FileAccess.Write);
                }
                sw = new StreamWriter(fs);
                StringBuilder str = new StringBuilder();
                str.Append("Time:    " + time.ToString() + "\r\n");
                str.Append("Action:  " + action + "\r\n");
                str.Append("Message: " + strMessage + "\r\n");
                str.Append("-----------------------------------------------------------\r\n\r\n");
                sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "   ---   " + str.ToString());
                sw.Close();
                fs.Close();
            }
            catch { }
        }
    }
}

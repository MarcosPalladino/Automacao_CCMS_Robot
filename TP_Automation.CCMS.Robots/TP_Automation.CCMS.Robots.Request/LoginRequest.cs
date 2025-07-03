using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using TP_Automation.CCMS.Robots.Model;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Request
{
    internal class LoginRequest : BaseRequest
    {
        public LoginResult Login(string user, string pass)
        {
            LoginResult loginResult = new LoginResult();
            try
            {
                HttpWebResponse response = null;
                if (!Request_LoginPage(out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = "Falha ao enviar o request da tela inicial";
                    return loginResult;
                }
                string responseBody = GetResponseBody(response);
                response.Close();
                if (!Request_PostLogin(user, pass, out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = "Falha ao enviar o POST de autenticação";
                    return loginResult;
                }
                responseBody = GetResponseBody(response);
                response.Close();
                if (!Request_Index(out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = "Falha ao enviar o request pós login";
                    return loginResult;
                }
                responseBody = GetResponseBody(response);
                response.Close();
                string text = responseBody.Substring(responseBody.IndexOf("{\"frmView\""));
                text = text.Substring(0, text.IndexOf("};") + 1);
                FormJson formJson = JsonConvert.DeserializeObject<FormJson>(text);
                if (!Request_Home(formJson.CurrentUserInfo.Ident, out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = "Falha ao enviar o request de home page do CCMS";
                    return loginResult;
                }
                responseBody = GetResponseBody(response);
                response.Close();
                loginResult.Sessao = cookieContainer;
                loginResult.Mensagens = new List<Mensagem>();

                responseBody = responseBody.Replace("\"\"", "\"");

                HomeJson homeJson = JsonConvert.DeserializeObject<HomeJson>(responseBody);
                if (homeJson != null && homeJson.Result != null && homeJson.Result.Messages != null)
                {
                    foreach (ResultMessage message in homeJson.Result.Messages)
                    {
                        if (message.Message == null || !message.Message.Any())
                        {
                            continue;
                        }
                        foreach (PurpleMessage item in message.Message)
                        {
                            Mensagem mensagem = new Mensagem();
                            mensagem.Ident = item.Anchor.Data.Ident;
                            mensagem.EmployeeIdent = item.EmployeeIdent.ToString();
                            mensagem.Data = Convert.ToDateTime(item.WhenFull.ToString("yyyy-MM-dd HH:mm:ss"));
                            mensagem.Titulo = item.Message.Subject;
                            mensagem.NecessitaConfirmacaoDeLeitura = item.Message.From.Contains("Needs Acknowledged");
                            loginResult.Mensagens.Add(mensagem);
                        }
                    }
                }
                loginResult.ProcessOk = true;
            }
            catch (Exception ex)
            {
                loginResult.ProcessOk = false;
                loginResult.MsgCatch = ex.Message;
            }
            return loginResult;
        }

        private bool Request_LoginPage(out HttpWebResponse response)
        {
            response = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/");
                httpWebRequest.KeepAlive = true;
                httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
                httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
                httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
                httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
                httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
                httpWebRequest.Headers.Add("Sec-Fetch-Site", "none");
                httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
                httpWebRequest.Headers.Add("Sec-Fetch-User", "?1");
                httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
                httpWebRequest.CookieContainer = cookieContainer;
                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                if (ex.Status != WebExceptionStatus.ProtocolError)
                {
                    return false;
                }
                response = (HttpWebResponse)ex.Response;
            }
            catch (Exception)
            {
                if (response != null)
                {
                    response.Close();
                }
                return false;
            }
            return true;
        }

        private bool Request_PostLogin(string user, string pass, out HttpWebResponse response)
        {
            response = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/auth/LOGIN");
                httpWebRequest.KeepAlive = true;
                httpWebRequest.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
                httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
                httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
                httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
                httpWebRequest.Headers.Add("Origin", "https://www.seadc.ccms.teleperformance.com");
                httpWebRequest.ContentType = "application/x-www-form-urlencoded";
                httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
                httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
                httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
                httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
                httpWebRequest.Headers.Add("Sec-Fetch-User", "?1");
                httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
                httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/index.html";
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br, zstd");
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-PT,pt;q=0.9,en-US;q=0.8,en;q=0.7");
                httpWebRequest.CookieContainer = cookieContainer;
                httpWebRequest.Method = "POST";
                httpWebRequest.ServicePoint.Expect100Continue = false;
                string s = @"destination=%2Fccms-bin%2Floading.pl%3Flocation%3D%252Fcgi-bin%252Fhome.pl&credential_0=" + user + "&credential_1=" + pass;
                byte[] bytes = Encoding.UTF8.GetBytes(s);
                httpWebRequest.ContentLength = bytes.Length;
                Stream requestStream = httpWebRequest.GetRequestStream();
                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();
                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                if (ex.Status != WebExceptionStatus.ProtocolError)
                {
                    return false;
                }
                response = (HttpWebResponse)ex.Response;
            }
            catch (Exception)
            {
                if (response != null)
                {
                    response.Close();
                }
                return false;
            }
            return true;
        }

        private bool Request_Index(out HttpWebResponse response)
        {
            response = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/cgi-bin/home.pl");
                httpWebRequest.KeepAlive = true;
                httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"95\", \"Chromium\";v=\"95\", \";Not A Brand\";v=\"99\"");
                httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
                httpWebRequest.Headers.Add("sec-ch-ua-platform", "\"Windows\"");
                httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
                httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/95.0.4638.69 Safari/537.36";
                httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
                httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
                httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
                httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
                httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/loading.pl?location=%2Fcgi-bin%2Fhome.pl";
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
                httpWebRequest.CookieContainer = cookieContainer;
                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                if (ex.Status != WebExceptionStatus.ProtocolError)
                {
                    return false;
                }
                response = (HttpWebResponse)ex.Response;
            }
            catch (Exception)
            {
                if (response != null)
                {
                    response.Close();
                }
                return false;
            }
            return true;
        }

        private bool Request_Home(string employeeIdent, out HttpWebResponse response)
        {
            response = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
                HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/home.pl");
                httpWebRequest.KeepAlive = true;
                httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
                httpWebRequest.Accept = "application/json, text/javascript, */*; q=0.01";
                httpWebRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
                httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
                httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
                httpWebRequest.ContentType = "application/json";
                httpWebRequest.Headers.Add("Origin", "https://www.seadc.ccms.teleperformance.com");
                httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
                httpWebRequest.Headers.Add("Sec-Fetch-Mode", "cors");
                httpWebRequest.Headers.Add("Sec-Fetch-Dest", "empty");
                httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/index.html";
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
                httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
                httpWebRequest.CookieContainer = cookieContainer;
                httpWebRequest.Method = "POST";
                httpWebRequest.ServicePoint.Expect100Continue = false;
                string s = "{\"version\":\"1.1\",\"method\":\"PMC.Fetch\",\"params\":{\"sources\":\"EMPLOYEE-ACTION-FORM,CALIBRATION,EMPLOYEE-COMM-NEEDS-ACK,EMPLOYEE-COMM-NEEDS-UNREAD,EMPLOYEE-INFORMATION-EXCHANGE,EMPLOYEE-MONITOR,EMPLOYEE-OBSERVATION,EMPLOYEE-PA-COACHING,EMPLOYEE-SCHED-REQ,EMPLOYEE-SERVICE-ALT,EMPLOYEE-SERVICE-DESK,EMPLOYEE-SUPPORT-REQ,EMPLOYEE-SURVEY\",\"employee_ident\":" + employeeIdent + ",\"gmt_before\":" + GetSecondsTimeStamp() + ",\"message_id_not\":[],\"limit\":40},\"id\":" + GetTimeStamp() + "}";
                byte[] bytes = Encoding.UTF8.GetBytes(s);
                httpWebRequest.ContentLength = bytes.Length;
                Stream requestStream = httpWebRequest.GetRequestStream();
                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();
                response = (HttpWebResponse)httpWebRequest.GetResponse();
            }
            catch (WebException ex)
            {
                if (ex.Status != WebExceptionStatus.ProtocolError)
                {
                    return false;
                }
                response = (HttpWebResponse)ex.Response;
            }
            catch (Exception)
            {
                if (response != null)
                {
                    response.Close();
                }
                return false;
            }
            return true;
        }
    }
}

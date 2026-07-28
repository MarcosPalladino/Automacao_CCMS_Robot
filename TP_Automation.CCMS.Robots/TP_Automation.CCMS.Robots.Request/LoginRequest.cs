using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
                    loginResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request da tela inicial");
                    return loginResult;
                }

                string responseBody = GetResponseBody(response);
                response.Close();

                if (!Request_PostLogin(user, pass, out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = BuildRequestErrorMessage("Falha ao enviar o POST de autenticacao");
                    return loginResult;
                }

                responseBody = GetResponseBody(response);
                response.Close();

                if (!Request_Index(out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request pos-login");
                    return loginResult;
                }

                responseBody = GetResponseBody(response);
                response.Close();

                string formJsonText = GetFormJson(responseBody);
                if (string.IsNullOrEmpty(formJsonText))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = BuildUnexpectedResponseMessage("Falha ao localizar os dados da sessao apos login. Verifique usuario/senha, VPN/rede e permissoes no CCMS", responseBody);
                    return loginResult;
                }

                FormJson formJson = JsonConvert.DeserializeObject<FormJson>(formJsonText);
                if (formJson?.CurrentUserInfo == null || string.IsNullOrWhiteSpace(formJson.CurrentUserInfo.Ident))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = "Falha ao identificar o usuario logado na resposta do CCMS";
                    return loginResult;
                }

                if (!Request_Home(formJson.CurrentUserInfo.Ident, out response))
                {
                    loginResult.ProcessOk = false;
                    loginResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request de home page do CCMS");
                    return loginResult;
                }

                responseBody = GetResponseBody(response);
                response.Close();

                loginResult.Sessao = cookieContainer;
                loginResult.Mensagens = new List<Mensagem>();

                HomeJson homeJson = DeserializeHomeJson(responseBody);
                if (homeJson?.Result?.Messages != null)
                {
                    foreach (ResultMessage message in homeJson.Result.Messages)
                    {
                        if (message.Message == null || !message.Message.Any())
                        {
                            continue;
                        }

                        foreach (PurpleMessage item in message.Message)
                        {
                            if (item?.Anchor?.Data == null || item.Message == null)
                            {
                                continue;
                            }

                            try
                            {
                                Mensagem mensagem = new Mensagem
                                {
                                    Ident = item.Anchor.Data.Ident,
                                    EmployeeIdent = item.EmployeeIdent.ToString(),
                                    Data = item.WhenFull.DateTime,
                                    Titulo = WebUtility.HtmlDecode(item.Message.Subject),
                                    NecessitaConfirmacaoDeLeitura = item.Message.From?.Contains("Needs Acknowledged") ?? false
                                };

                                loginResult.Mensagens.Add(mensagem);
                            }
                            catch (Exception exItem)
                            {
                                string ident = item.Anchor.Data.Ident ?? "?";
                                string linha = "[" + ident + "] " + exItem;
                                loginResult.ErroDetalhado = string.IsNullOrEmpty(loginResult.ErroDetalhado) ? linha : loginResult.ErroDetalhado + Environment.NewLine + linha;
                            }
                        }
                    }
                }

                loginResult.ProcessOk = true;
            }
            catch (Exception ex)
            {
                loginResult.ProcessOk = false;
                loginResult.MsgCatch = ex.Message;
                loginResult.ErroDetalhado = ex.ToString();
            }

            return loginResult;
        }

        private bool Request_LoginPage(out HttpWebResponse response)
        {
            HttpWebRequest request = CreateRequest("/");
            ApplyNavigationHeaders(request, "none", true);
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");

            return TryGetResponse(request, out response);
        }

        private bool Request_PostLogin(string user, string pass, out HttpWebResponse response)
        {
            HttpWebRequest request = CreateRequest("/auth/LOGIN");
            request.Method = "POST";
            request.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
            request.ContentType = "application/x-www-form-urlencoded";
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-PT,pt;q=0.9,en-US;q=0.8,en;q=0.7");
            SetOrigin(request);
            SetReferer(request, "/index.html");
            ApplyNavigationHeaders(request, "same-origin", true);

            string body = "destination=%2Fccms-bin%2Floading.pl%3Flocation%3D%252Fcgi-bin%252Fhome.pl&credential_0=" + UrlEncode(user) + "&credential_1=" + UrlEncode(pass);
            WriteRequestBody(request, body);

            return TryGetResponse(request, out response);
        }

        private bool Request_Index(out HttpWebResponse response)
        {
            HttpWebRequest request = CreateRequest("/cgi-bin/home.pl");
            ApplyNavigationHeaders(request, "same-origin");
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
            SetReferer(request, "/ccms-bin/loading.pl?location=%2Fcgi-bin%2Fhome.pl");

            return TryGetResponse(request, out response);
        }

        private bool Request_Home(string employeeIdent, out HttpWebResponse response)
        {
            HttpWebRequest request = CreateRequest("/ccms-bin/home.pl");
            request.Method = "POST";
            ApplyAjaxHeaders(request, "application/json");
            request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
            SetReferer(request, "/index.html");

            string body = "{\"version\":\"1.1\",\"method\":\"PMC.Fetch\",\"params\":{\"sources\":\"EMPLOYEE-ACTION-FORM,CALIBRATION,EMPLOYEE-COMM-NEEDS-ACK,EMPLOYEE-COMM-NEEDS-UNREAD,EMPLOYEE-INFORMATION-EXCHANGE,EMPLOYEE-MONITOR,EMPLOYEE-OBSERVATION,EMPLOYEE-PA-COACHING,EMPLOYEE-SCHED-REQ,EMPLOYEE-SERVICE-ALT,EMPLOYEE-SERVICE-DESK,EMPLOYEE-SUPPORT-REQ,EMPLOYEE-SURVEY\",\"employee_ident\":" + employeeIdent + ",\"gmt_before\":" + GetSecondsTimeStamp() + ",\"message_id_not\":[],\"limit\":40},\"id\":" + GetTimeStamp() + "}";
            WriteRequestBody(request, body);

            return TryGetResponse(request, out response);
        }

        private string GetFormJson(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return null;
            }

            int startIndex = responseBody.IndexOf("{\"frmView\"", StringComparison.Ordinal);
            if (startIndex < 0)
            {
                return null;
            }

            string formJson = responseBody.Substring(startIndex);
            int endIndex = formJson.IndexOf("};", StringComparison.Ordinal);
            if (endIndex < 0)
            {
                return null;
            }

            return formJson.Substring(0, endIndex + 1);
        }

        private HomeJson DeserializeHomeJson(string responseBody)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<HomeJson>(responseBody);
        }
    }
}

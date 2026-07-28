using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using HtmlAgilityPack;
using Newtonsoft.Json;
using TP_Automation.CCMS.Robots.Helpers;
using TP_Automation.CCMS.Robots.Model;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Request
{
	internal class CapturaMensagensRequest : BaseRequest
	{
		public CapturaMensagensRequest(CookieContainer sessao)
		{
			cookieContainer = sessao;
		}

		internal CapturaMensagensResult CapturaMensagens(List<Mensagem> mensagens, bool confirmarLeitura = false)
		{
			CapturaMensagensResult capturaMensagensResult = new CapturaMensagensResult();
			try
			{
				HttpWebResponse response = null;
				capturaMensagensResult.Mensagens = new List<Mensagem>();

				foreach (Mensagem mensagen in mensagens ?? new List<Mensagem>())
				{
					if (string.IsNullOrEmpty(mensagen.Ident))
					{
						continue;
					}

					if (!Request_CapturaTextoMensagem(mensagen.EmployeeIdent, mensagen.Ident, out response))
					{
						capturaMensagensResult.ProcessOk = false;
						capturaMensagensResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request de carregamento da mensagem");
						return capturaMensagensResult;
					}

					string text = GetResponseBody(response);
					response.Close();

					string messageHtml = ExtractMessageHtml(text);
					if (string.IsNullOrEmpty(messageHtml))
					{
						capturaMensagensResult.ProcessOk = false;
						capturaMensagensResult.Msg = BuildUnexpectedResponseMessage("Falha ao capturar o conteudo da mensagem no HTML", text);
						return capturaMensagensResult;
					}

					HtmlHelper htmlHelper = new HtmlHelper(messageHtml);
					Mensagem mensagem = new Mensagem
					{
						Ident = mensagen.Ident,
						EmployeeIdent = mensagen.EmployeeIdent,
						Data = mensagen.Data,
						Titulo = mensagen.Titulo,
						NecessitaConfirmacaoDeLeitura = mensagen.NecessitaConfirmacaoDeLeitura,
						Conteudo = WebUtility.HtmlDecode(htmlHelper.document.DocumentNode.InnerText)
					};

					if (confirmarLeitura)
					{
						if (!Request_ConfirmarLeitura(mensagen.EmployeeIdent, mensagen.Ident, out response))
						{
							capturaMensagensResult.ProcessOk = false;
							capturaMensagensResult.Msg = BuildRequestErrorMessage("Falha ao realizar a confirmacao de leitura da mensagem");
							return capturaMensagensResult;
						}

						text = GetResponseBody(response);
						response.Close();

						Thread.Sleep(3200);

						if (!Request_FinalizaConfirmacaoLeitura(mensagen.EmployeeIdent, mensagen.Ident, out response))
						{
							capturaMensagensResult.ProcessOk = false;
							capturaMensagensResult.Msg = BuildRequestErrorMessage("Falha ao realizar a finalizacao da confirmacao de leitura da mensagem");
							return capturaMensagensResult;
						}

						text = GetResponseBody(response);
						response.Close();
					}

					capturaMensagensResult.Mensagens.Add(mensagem);
				}

				capturaMensagensResult.Sessao = cookieContainer;
				capturaMensagensResult.ProcessOk = true;
			}
			catch (Exception ex)
			{
				capturaMensagensResult.ProcessOk = false;
				capturaMensagensResult.MsgCatch = ex.Message;
			}

			return capturaMensagensResult;
		}

		private string ExtractMessageHtml(string html)
		{
			if (string.IsNullOrWhiteSpace(html))
			{
				return null;
			}

			HtmlHelper htmlHelper = new HtmlHelper(html);
			IEnumerable<HtmlNode> scripts = htmlHelper.GetElementsByTagName("script");
			HtmlNode script = htmlHelper.GetElementContainsInnerText(scripts, ").encloseHtml({\"data\":");
			if (script == null)
			{
				return null;
			}

			string scriptText = script.InnerText;
			int methodIndex = scriptText.IndexOf("encloseHtml(", StringComparison.Ordinal);
			if (methodIndex < 0)
			{
				return null;
			}

			int jsonStart = scriptText.IndexOf("(", methodIndex, StringComparison.Ordinal);
			if (jsonStart < 0)
			{
				return null;
			}

			jsonStart++;
			int jsonEnd = scriptText.IndexOf(");", jsonStart, StringComparison.Ordinal);
			if (jsonEnd < 0)
			{
				return null;
			}

			string json = scriptText.Substring(jsonStart, jsonEnd - jsonStart);
			try
			{
				Dictionary<string, string> payload = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
				string data;
				return payload != null && payload.TryGetValue("data", out data) ? data : null;
			}
			catch
			{
				return null;
			}
		}

		private bool Request_CapturaTextoMensagem(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest(BuildCommunicationPath(employeeIdent, messageIdent));
			ApplyNavigationHeaders(request, "same-origin", true);
			request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
			SetReferer(request, "/index.html");

			return TryGetResponse(request, out response);
		}

		private bool Request_ConfirmarLeitura(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest(BuildConfirmCommunicationPath(employeeIdent, messageIdent));
			ApplyNavigationHeaders(request, "same-origin", true);
			request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
			SetReferer(request, BuildCommunicationPath(employeeIdent, messageIdent));

			return TryGetResponse(request, out response);
		}

		private bool Request_FinalizaConfirmacaoLeitura(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest(BuildCommunicationPath(employeeIdent, messageIdent));
			request.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
			ApplyNavigationHeaders(request, "same-origin");
			request.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9");
			SetReferer(request, BuildCommunicationPath(employeeIdent, messageIdent));

			return TryGetResponse(request, out response);
		}

		private string BuildCommunicationPath(string employeeIdent, string messageIdent)
		{
			return "/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&employee_ident=" + UrlEncode(employeeIdent) + "&ident=" + UrlEncode(messageIdent);
		}

		private string BuildConfirmCommunicationPath(string employeeIdent, string messageIdent)
		{
			return "/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&new_communication=1&employee_ident=" + UrlEncode(employeeIdent) + "&ident=" + UrlEncode(messageIdent) + "&frmOption=ACK";
		}
	}
}

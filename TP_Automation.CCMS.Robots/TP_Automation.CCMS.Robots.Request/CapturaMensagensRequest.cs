using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using HtmlAgilityPack;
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
				string text = null;
				HtmlHelper htmlHelper = null;
				capturaMensagensResult.Mensagens = new List<Mensagem>();
				foreach (Mensagem mensagen in mensagens)
				{
					Console.WriteLine($"Mensagem: {mensagen.Titulo} | Data: {mensagen.Data}");
					if (string.IsNullOrEmpty(mensagen.Ident))
					{
						continue;
					}
					if (!Request_CapturaTextoMensagem(mensagen.EmployeeIdent, mensagen.Ident, out response))
					{
						capturaMensagensResult.ProcessOk = false;
						capturaMensagensResult.Msg = "Falha ao enviar o request de carregamento da mensagem";
						return capturaMensagensResult;
					}
					text = GetResponseBody(response);
					response.Close();
					htmlHelper = new HtmlHelper(text);
					IEnumerable<HtmlNode> elementsByTagName = htmlHelper.GetElementsByTagName("script");
					HtmlNode elementContainsInnerText = htmlHelper.GetElementContainsInnerText(elementsByTagName, ").encloseHtml({\"data\":");
					if (elementContainsInnerText == null)
					{
						capturaMensagensResult.ProcessOk = false;
						capturaMensagensResult.Msg = "Falha ao capturar o conteúdo da mensagem no HTML";
						return capturaMensagensResult;
					}
					string text2 = elementContainsInnerText.OuterHtml.Substring(elementContainsInnerText.OuterHtml.IndexOf("({\"data\":\"") + 10);
					text2 = text2.Substring(0, text2.IndexOf("\"});"));
					HtmlHelper htmlHelper2 = new HtmlHelper(text2);
					Mensagem mensagem = new Mensagem();
					mensagem.Ident = mensagen.Ident;
					mensagem.EmployeeIdent = mensagen.EmployeeIdent;
					mensagem.Data = mensagen.Data;
					mensagem.Titulo = mensagen.Titulo;
					mensagem.NecessitaConfirmacaoDeLeitura = mensagen.NecessitaConfirmacaoDeLeitura;
					mensagem.Conteudo = htmlHelper2.document.DocumentNode.InnerText;
					Console.WriteLine("Corpo: " + mensagem.Conteudo);
					if (confirmarLeitura)
					{
						if (!Request_ConfirmarLeitura(mensagen.EmployeeIdent, mensagen.Ident, out response))
						{
							capturaMensagensResult.ProcessOk = false;
							capturaMensagensResult.Msg = "Falha ao realizar a confirmação de leitura da mensagem";
							return capturaMensagensResult;
						}
						text = GetResponseBody(response);
						response.Close();
						Thread.Sleep(3200);
						if (!Request_FinalizaConfirmacaoLeitura(mensagen.EmployeeIdent, mensagen.Ident, out response))
						{
							capturaMensagensResult.ProcessOk = false;
							capturaMensagensResult.Msg = "Falha ao realizar a finalização da confirmação de leitura da mensagem";
							return capturaMensagensResult;
						}
						text = GetResponseBody(response);
						response.Close();
						Console.WriteLine("Mensagem lida com sucesso");
					}
					capturaMensagensResult.Mensagens.Add(mensagem);
					Console.WriteLine("");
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

		private bool Request_CapturaTextoMensagem(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&employee_ident=" + employeeIdent + "&ident=" + messageIdent);
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
				httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
				httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
				httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
				httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
				httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
				httpWebRequest.Headers.Add("Sec-Fetch-User", "?1");
				httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/index.html";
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

		private bool Request_ConfirmarLeitura(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&new_communication=1&employee_ident=" + employeeIdent + "&ident=" + messageIdent + "&frmOption=ACK");
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
				httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
				httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
				httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
				httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
				httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
				httpWebRequest.Headers.Add("Sec-Fetch-User", "?1");
				httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&employee_ident=" + employeeIdent + "&ident=" + messageIdent;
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

		private bool Request_FinalizaConfirmacaoLeitura(string employeeIdent, string messageIdent, out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&employee_ident=" + employeeIdent + "&ident=" + messageIdent);
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
				httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
				httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
				httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
				httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
				httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
				httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
				httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/communication.pl?frmTarget=NEW_COMMUNICATION&employee_ident=" + employeeIdent + "&ident=" + messageIdent;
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
	}
}

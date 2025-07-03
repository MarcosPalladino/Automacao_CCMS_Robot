using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using HtmlAgilityPack;
using TP_Automation.CCMS.Robots.Helpers;
using TP_Automation.CCMS.Robots.Model;
using TP_Automation.CCMS.Robots.Result;

namespace TP_Automation.CCMS.Robots.Request
{
	internal class ConsultaColaboradorRequest : BaseRequest
	{
		public ConsultaColaboradorRequest(CookieContainer sessao)
		{
			cookieContainer = sessao;
		}

		internal ConsultaColaboradorResult ConsultaColaborador(string cpf)
		{
			ConsultaColaboradorResult consultaColaboradorResult = new ConsultaColaboradorResult();
			try
			{
				HttpWebResponse response = null;
				if (!Request_ReportEmployeeSearch(out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Falha ao enviar o POST de carregamento da tela de busca";
					return consultaColaboradorResult;
				}
				string responseBody = GetResponseBody(response);
				response.Close();
				if (!Request_EmployeeSearch(out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Falha ao enviar o request da tela de busca";
					return consultaColaboradorResult;
				}
				responseBody = GetResponseBody(response);
				response.Close();
				if (!Request_EmployeeSearchCpf(cpf, out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Falha ao enviar o POST de busca de funcionário";
					return consultaColaboradorResult;
				}
				responseBody = GetResponseBody(response);
				response.Close();
				HtmlHelper htmlHelper = new HtmlHelper(responseBody);
				IEnumerable<HtmlNode> elementsByTagName = htmlHelper.GetElementsByTagName("div");
				HtmlNode elementByProperty = htmlHelper.GetElementByProperty(elementsByTagName, "id", "result");
				if (elementByProperty == null)
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Não foi localizado a tabela de resultados";
					return consultaColaboradorResult;
				}
				htmlHelper = new HtmlHelper(elementByProperty.OuterHtml);
				IEnumerable<HtmlNode> elementsByTagName2 = htmlHelper.GetElementsByTagName("a");
				if (!elementsByTagName2.Any())
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Não foi localizado link com o código do colaborador";
					return consultaColaboradorResult;
				}
				string innerText = elementsByTagName2.FirstOrDefault().InnerText;
				if (!Request_SearchResult(innerText, out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Falha ao enviar o request dos resultados de busca";
					return consultaColaboradorResult;
				}
				responseBody = GetResponseBody(response);
				response.Close();
				Colaborador colaborador = new Colaborador();
				htmlHelper = new HtmlHelper(responseBody);
				IEnumerable<HtmlNode> elementsByTagName3 = htmlHelper.GetElementsByTagName("li");
				colaborador.Departamento = htmlHelper.GetElementByProperty(elementsByTagName3, "class", "department").InnerText;
				colaborador.CargoCompleto = htmlHelper.GetElementByProperty(elementsByTagName3, "class", "title_short").InnerText;
				colaborador.Cargo = htmlHelper.GetElementByProperty(elementsByTagName3, "class", "subtitle").InnerText;
				colaborador.Status = htmlHelper.GetElementByProperty(elementsByTagName3, "class", "status_0").InnerText;
				colaborador.Titulo = ObterCampoPagina(elementsByTagName3, "Title");
				colaborador.PrimeiroNome = ObterCampoPagina(elementsByTagName3, "First Name");
				colaborador.SobrenomeDoMeio = ObterCampoPagina(elementsByTagName3, "Middle Name");
				colaborador.UltimoSobrenome = ObterCampoPagina(elementsByTagName3, "Last Name");
				colaborador.Email = ObterCampoPagina(elementsByTagName3, "Email Address");
				colaborador.Identificador = ObterCampoPagina(elementsByTagName3, "Ident");
				colaborador.Empresa = ObterCampoPagina(elementsByTagName3, "Company");
				colaborador.Localizacao = ObterCampoPagina(elementsByTagName3, "Location");
				colaborador.LocalizacaoFusoHorario = ObterCampoPagina(elementsByTagName3, "Location - Timezone");
				colaborador.IdentificadorPrograma = ObterCampoPagina(elementsByTagName3, "Program Ident");
				colaborador.Programa = ObterCampoPagina(elementsByTagName3, "Program");
				colaborador.IdentificadorGestor = ObterCampoPagina(elementsByTagName3, "Manager Ident");
				colaborador.Gestor = ObterCampoPagina(elementsByTagName3, "Manager");
				colaborador.EmailGestor = ObterCampoPagina(elementsByTagName3, "Manager Email");
				colaborador.TemAcessoInternet = ObterCampoPagina(elementsByTagName3, "Has Internet Access");
				colaborador.UltimoInicioDeSessao = ObterCampoPagina(elementsByTagName3, "Last Log in");
				colaborador.GrupoCodigoDePosto = ObterCampoPagina(elementsByTagName3, "Position Code Group");
				colaborador.CargoCodigoDepartamento = ObterCampoPagina(elementsByTagName3, "Position Code Department");
				colaborador.TipoDeCodigoDePosto = ObterCampoPagina(elementsByTagName3, "Position Code Type");
				colaborador.TituloDePosto = ObterCampoPagina(elementsByTagName3, "Position Title");
				colaborador.DataDeNascimento = ObterCampoPagina(elementsByTagName3, "Date of Birth");
				colaborador.Sexo = ObterCampoPagina(elementsByTagName3, "Gender");
				colaborador.Raca = ObterCampoPagina(elementsByTagName3, "Race");
				colaborador.DataDeContratacao = ObterCampoPagina(elementsByTagName3, "Hire Date");
				consultaColaboradorResult.Colaborador = colaborador;
				consultaColaboradorResult.ProcessOk = true;
			}
			catch (Exception ex)
			{
				consultaColaboradorResult.ProcessOk = false;
				consultaColaboradorResult.MsgCatch = ex.Message;
			}
			return consultaColaboradorResult;
		}

		private string ObterCampoPagina(IEnumerable<HtmlNode> itens, string header)
		{
			string result = null;
			foreach (HtmlNode iten in itens)
			{
				HtmlHelper htmlHelper = new HtmlHelper(iten.OuterHtml);
				IEnumerable<HtmlNode> elementsByTagName = htmlHelper.GetElementsByTagName("h3");
				if (elementsByTagName.Any((HtmlNode x) => x.InnerText.Equals(header)))
				{
					result = htmlHelper.GetElementsByTagName("p").First().InnerText;
					break;
				}
			}
			return result;
		}

		private bool Request_ReportEmployeeSearch(out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/report/employee/search.pl");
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
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/";
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
				httpWebRequest.CookieContainer = cookieContainer;
				httpWebRequest.Method = "POST";
				httpWebRequest.ServicePoint.Expect100Continue = false;
				string s = "quick_search=";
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

		private bool Request_EmployeeSearch(out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/search.pl");
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
				httpWebRequest.Accept = "application/json, text/javascript, */*; q=0.01";
				httpWebRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
				httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
				httpWebRequest.ContentType = "application/x-www-form-urlencoded; charset=UTF-8";
				httpWebRequest.Headers.Add("Origin", "https://www.seadc.ccms.teleperformance.com");
				httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
				httpWebRequest.Headers.Add("Sec-Fetch-Mode", "cors");
				httpWebRequest.Headers.Add("Sec-Fetch-Dest", "empty");
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/report/employee/search.pl";
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
				httpWebRequest.CookieContainer = cookieContainer;
				httpWebRequest.Method = "POST";
				httpWebRequest.ServicePoint.Expect100Continue = false;
				string s = "frmTarget=XMLHTTP&frmOption=AUTHEDLCP&frmAction=VIEW&want=location_ident&events=change&sec_function_ident=135&sec_type=1&status=E%2CD&have=company_ident&company_ident=153";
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

		private bool Request_EmployeeSearchCpf(string cpf, out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/report/employee/search.pl");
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
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/report/employee/search.pl";
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
				httpWebRequest.CookieContainer = cookieContainer;
				httpWebRequest.Method = "POST";
				httpWebRequest.ServicePoint.Expect100Continue = false;
				string s = "frmTarget=search.pl&frmOption=MAIN&frmAction=SUBMIT&last_name=&first_name=&employee_ident=&manager_ident=&company_ident=153&email_address=&hourly_status=&login_id=&ETN_type=&ETN=" + cpf + "&status=E&status=A&status=L&training_class_ident=";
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

		private bool Request_SearchResult(string employeeIdent, out HttpWebResponse response)
		{
			response = null;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.seadc.ccms.teleperformance.com/ccms-bin/employee/profile.pl?employee_ident=" + employeeIdent);
				httpWebRequest.KeepAlive = true;
				httpWebRequest.Headers.Add("Upgrade-Insecure-Requests", "1");
				httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.82 Safari/537.36";
				httpWebRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
				httpWebRequest.Headers.Add("Sec-Fetch-Site", "same-origin");
				httpWebRequest.Headers.Add("Sec-Fetch-Mode", "navigate");
				httpWebRequest.Headers.Add("Sec-Fetch-User", "?1");
				httpWebRequest.Headers.Add("Sec-Fetch-Dest", "document");
				httpWebRequest.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"89\", \"Chromium\";v=\"89\", \";Not A Brand\";v=\"99\"");
				httpWebRequest.Headers.Add("sec-ch-ua-mobile", "?0");
				httpWebRequest.Referer = "https://www.seadc.ccms.teleperformance.com/ccms-bin/report/employee/search.pl";
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate, br");
				httpWebRequest.Headers.Set(HttpRequestHeader.AcceptLanguage, "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7");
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

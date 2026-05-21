using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
					consultaColaboradorResult.Msg = BuildRequestErrorMessage("Falha ao enviar o POST de carregamento da tela de busca");
					return consultaColaboradorResult;
				}

				string responseBody = GetResponseBody(response);
				response.Close();

				if (!Request_EmployeeSearch(out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request da tela de busca");
					return consultaColaboradorResult;
				}

				responseBody = GetResponseBody(response);
				response.Close();

				if (!Request_EmployeeSearchCpf(cpf, out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = BuildRequestErrorMessage("Falha ao enviar o POST de busca de funcionario");
					return consultaColaboradorResult;
				}

				responseBody = GetResponseBody(response);
				response.Close();

				HtmlHelper htmlHelper = new HtmlHelper(responseBody);
				IEnumerable<HtmlNode> divs = htmlHelper.GetElementsByTagName("div");
				HtmlNode result = htmlHelper.GetElementByProperty(divs, "id", "result");
				if (result == null)
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = BuildUnexpectedResponseMessage("Nao foi localizada a tabela de resultados", responseBody);
					return consultaColaboradorResult;
				}

				htmlHelper = new HtmlHelper(result.OuterHtml);
				IEnumerable<HtmlNode> links = htmlHelper.GetElementsByTagName("a");
				string employeeIdent = links.FirstOrDefault()?.InnerText?.Trim();
				if (string.IsNullOrWhiteSpace(employeeIdent))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = "Nao foi localizado link com o codigo do colaborador";
					return consultaColaboradorResult;
				}

				if (!Request_SearchResult(employeeIdent, out response))
				{
					consultaColaboradorResult.ProcessOk = false;
					consultaColaboradorResult.Msg = BuildRequestErrorMessage("Falha ao enviar o request dos resultados de busca");
					return consultaColaboradorResult;
				}

				responseBody = GetResponseBody(response);
				response.Close();

				htmlHelper = new HtmlHelper(responseBody);
				IEnumerable<HtmlNode> itens = htmlHelper.GetElementsByTagName("li");
				Colaborador colaborador = new Colaborador
				{
					Departamento = GetElementText(htmlHelper, itens, "class", "department"),
					CargoCompleto = GetElementText(htmlHelper, itens, "class", "title_short"),
					Cargo = GetElementText(htmlHelper, itens, "class", "subtitle"),
					Status = GetElementText(htmlHelper, itens, "class", "status_0"),
					Titulo = ObterCampoPagina(itens, "Title"),
					PrimeiroNome = ObterCampoPagina(itens, "First Name"),
					SobrenomeDoMeio = ObterCampoPagina(itens, "Middle Name"),
					UltimoSobrenome = ObterCampoPagina(itens, "Last Name"),
					Email = ObterCampoPagina(itens, "Email Address"),
					Identificador = ObterCampoPagina(itens, "Ident"),
					Empresa = ObterCampoPagina(itens, "Company"),
					Localizacao = ObterCampoPagina(itens, "Location"),
					LocalizacaoFusoHorario = ObterCampoPagina(itens, "Location - Timezone"),
					IdentificadorPrograma = ObterCampoPagina(itens, "Program Ident"),
					Programa = ObterCampoPagina(itens, "Program"),
					IdentificadorGestor = ObterCampoPagina(itens, "Manager Ident"),
					Gestor = ObterCampoPagina(itens, "Manager"),
					EmailGestor = ObterCampoPagina(itens, "Manager Email"),
					TemAcessoInternet = ObterCampoPagina(itens, "Has Internet Access"),
					UltimoInicioDeSessao = ObterCampoPagina(itens, "Last Log in"),
					GrupoCodigoDePosto = ObterCampoPagina(itens, "Position Code Group"),
					CargoCodigoDepartamento = ObterCampoPagina(itens, "Position Code Department"),
					TipoDeCodigoDePosto = ObterCampoPagina(itens, "Position Code Type"),
					TituloDePosto = ObterCampoPagina(itens, "Position Title"),
					DataDeNascimento = ObterCampoPagina(itens, "Date of Birth"),
					Sexo = ObterCampoPagina(itens, "Gender"),
					Raca = ObterCampoPagina(itens, "Race"),
					DataDeContratacao = ObterCampoPagina(itens, "Hire Date")
				};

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
			foreach (HtmlNode item in itens)
			{
				HtmlHelper htmlHelper = new HtmlHelper(item.OuterHtml);
				IEnumerable<HtmlNode> headers = htmlHelper.GetElementsByTagName("h3");
				if (headers.Any(x => string.Equals(x.InnerText, header, StringComparison.OrdinalIgnoreCase)))
				{
					return htmlHelper.GetElementsByTagName("p").FirstOrDefault()?.InnerText;
				}
			}

			return null;
		}

		private string GetElementText(HtmlHelper htmlHelper, IEnumerable<HtmlNode> nodes, string propertyName, string propertyValue)
		{
			return htmlHelper.GetElementByProperty(nodes, propertyName, propertyValue)?.InnerText;
		}

		private bool Request_ReportEmployeeSearch(out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest("/ccms-bin/report/employee/search.pl");
			request.Method = "POST";
			request.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
			request.ContentType = "application/x-www-form-urlencoded";
			SetOrigin(request);
			ApplyNavigationHeaders(request, "same-origin", true);
			SetReferer(request, "/");
			WriteRequestBody(request, "quick_search=");

			return TryGetResponse(request, out response);
		}

		private bool Request_EmployeeSearch(out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest("/ccms-bin/search.pl");
			request.Method = "POST";
			ApplyAjaxHeaders(request, "application/x-www-form-urlencoded; charset=UTF-8");
			SetReferer(request, "/ccms-bin/report/employee/search.pl");
			string body = "frmTarget=XMLHTTP&frmOption=AUTHEDLCP&frmAction=VIEW&want=location_ident&events=change&sec_function_ident=135&sec_type=1&status=E%2CD&have=company_ident&company_ident=153";
			WriteRequestBody(request, body);

			return TryGetResponse(request, out response);
		}

		private bool Request_EmployeeSearchCpf(string cpf, out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest("/ccms-bin/report/employee/search.pl");
			request.Method = "POST";
			request.Headers.Set(HttpRequestHeader.CacheControl, "max-age=0");
			request.ContentType = "application/x-www-form-urlencoded";
			SetOrigin(request);
			ApplyNavigationHeaders(request, "same-origin", true);
			SetReferer(request, "/ccms-bin/report/employee/search.pl");

			string body = "frmTarget=search.pl&frmOption=MAIN&frmAction=SUBMIT&last_name=&first_name=&employee_ident=&manager_ident=&company_ident=153&email_address=&hourly_status=&login_id=&ETN_type=&ETN=" + UrlEncode(cpf) + "&status=E&status=A&status=L&training_class_ident=";
			WriteRequestBody(request, body);

			return TryGetResponse(request, out response);
		}

		private bool Request_SearchResult(string employeeIdent, out HttpWebResponse response)
		{
			HttpWebRequest request = CreateRequest("/ccms-bin/employee/profile.pl?employee_ident=" + UrlEncode(employeeIdent));
			ApplyNavigationHeaders(request, "same-origin", true);
			SetReferer(request, "/ccms-bin/report/employee/search.pl");

			return TryGetResponse(request, out response);
		}
	}
}

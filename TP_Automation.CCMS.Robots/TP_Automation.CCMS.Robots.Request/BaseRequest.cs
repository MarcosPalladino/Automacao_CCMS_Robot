using System;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;

namespace TP_Automation.CCMS.Robots.Request
{
	internal class BaseRequest
	{
		private const string DefaultBaseUrl = "https://www.seadc.ccms.teleperformance.com";
		private const string DefaultUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/95.0.4638.69 Safari/537.36";
		private const string DefaultAcceptLanguage = "pt-BR,pt;q=0.9,en-US;q=0.8,en;q=0.7";

		public CookieContainer cookieContainer = new CookieContainer();

		protected string LastRequestError
		{
			get;
			private set;
		}

		protected string BaseUrl
		{
			get
			{
				return GetAppSetting("CCMS.BaseUrl", DefaultBaseUrl).TrimEnd('/');
			}
		}

		private int RequestTimeoutMilliseconds
		{
			get
			{
				int timeout;
				return int.TryParse(GetAppSetting("CCMS.RequestTimeoutMilliseconds", "60000"), out timeout) ? timeout : 60000;
			}
		}

		public string GetTimeStamp()
		{
			return ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds).ToString();
		}

		public string GetSecondsTimeStamp()
		{
			return ((int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString();
		}

		protected HttpWebRequest CreateRequest(string pathAndQuery)
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(BuildUrl(pathAndQuery));
			request.KeepAlive = true;
			request.UserAgent = DefaultUserAgent;
			request.CookieContainer = cookieContainer;
			request.Timeout = RequestTimeoutMilliseconds;
			request.ReadWriteTimeout = RequestTimeoutMilliseconds;
			request.AllowAutoRedirect = true;
			request.Headers.Set(HttpRequestHeader.AcceptEncoding, "gzip, deflate");
			request.Headers.Set(HttpRequestHeader.AcceptLanguage, DefaultAcceptLanguage);
			request.ServicePoint.Expect100Continue = false;

			return request;
		}

		protected void ApplyNavigationHeaders(HttpWebRequest request, string secFetchSite, bool includeFetchUser = false)
		{
			request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";
			request.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"95\", \"Chromium\";v=\"95\", \";Not A Brand\";v=\"99\"");
			request.Headers.Add("sec-ch-ua-mobile", "?0");
			request.Headers.Add("sec-ch-ua-platform", "\"Windows\"");
			request.Headers.Add("Upgrade-Insecure-Requests", "1");
			request.Headers.Add("Sec-Fetch-Site", secFetchSite);
			request.Headers.Add("Sec-Fetch-Mode", "navigate");
			if (includeFetchUser)
			{
				request.Headers.Add("Sec-Fetch-User", "?1");
			}
			request.Headers.Add("Sec-Fetch-Dest", "document");
		}

		protected void ApplyAjaxHeaders(HttpWebRequest request, string contentType)
		{
			request.Accept = "application/json, text/javascript, */*; q=0.01";
			request.ContentType = contentType;
			request.Headers.Add("X-Requested-With", "XMLHttpRequest");
			request.Headers.Add("sec-ch-ua", "\"Google Chrome\";v=\"95\", \"Chromium\";v=\"95\", \";Not A Brand\";v=\"99\"");
			request.Headers.Add("sec-ch-ua-mobile", "?0");
			request.Headers.Add("sec-ch-ua-platform", "\"Windows\"");
			request.Headers.Add("Origin", BaseUrl);
			request.Headers.Add("Sec-Fetch-Site", "same-origin");
			request.Headers.Add("Sec-Fetch-Mode", "cors");
			request.Headers.Add("Sec-Fetch-Dest", "empty");
		}

		protected void SetReferer(HttpWebRequest request, string refererPath)
		{
			if (!string.IsNullOrWhiteSpace(refererPath))
			{
				request.Referer = BuildUrl(refererPath);
			}
		}

		protected void SetOrigin(HttpWebRequest request)
		{
			request.Headers.Add("Origin", BaseUrl);
		}

		protected void WriteRequestBody(HttpWebRequest request, string body)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(body ?? string.Empty);
			request.ContentLength = bytes.Length;

			using (Stream requestStream = request.GetRequestStream())
			{
				requestStream.Write(bytes, 0, bytes.Length);
			}
		}

		protected bool TryGetResponse(HttpWebRequest request, out HttpWebResponse response)
		{
			LastRequestError = null;
			response = null;

			try
			{
				response = (HttpWebResponse)request.GetResponse();
				return true;
			}
			catch (WebException ex)
			{
				LastRequestError = GetWebExceptionMessage(ex);
				if (ex.Response != null)
				{
					ex.Response.Close();
				}
				return false;
			}
			catch (Exception ex)
			{
				LastRequestError = ex.Message;
				return false;
			}
		}

		protected string BuildRequestErrorMessage(string message)
		{
			if (string.IsNullOrWhiteSpace(LastRequestError))
			{
				return message;
			}

			return message + ": " + LastRequestError;
		}

		protected string BuildUnexpectedResponseMessage(string message, string responseBody)
		{
			string snippet = GetResponseSnippet(responseBody);
			if (string.IsNullOrEmpty(snippet))
			{
				return message;
			}

			return message + ". Trecho da resposta: " + snippet;
		}

		protected string GetResponseSnippet(string responseBody)
		{
			if (string.IsNullOrWhiteSpace(responseBody))
			{
				return null;
			}

			string snippet = responseBody.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
			while (snippet.Contains("  "))
			{
				snippet = snippet.Replace("  ", " ");
			}

			return snippet.Length > 300 ? snippet.Substring(0, 300) : snippet;
		}

		protected string UrlEncode(string value)
		{
			return WebUtility.UrlEncode(value ?? string.Empty);
		}

		internal string GetResponseBody(HttpWebResponse response)
		{
			if (response == null)
			{
				return null;
			}

			using (Stream stream = response.GetResponseStream())
			{
				Stream responseStream = stream;
				string contentEncoding = response.ContentEncoding ?? string.Empty;

				if (contentEncoding.IndexOf("gzip", StringComparison.OrdinalIgnoreCase) >= 0 && responseStream != null)
				{
					responseStream = new GZipStream(responseStream, CompressionMode.Decompress);
				}
				else if (contentEncoding.IndexOf("deflate", StringComparison.OrdinalIgnoreCase) >= 0 && responseStream != null)
				{
					responseStream = new DeflateStream(responseStream, CompressionMode.Decompress);
				}

				if (responseStream == null)
				{
					return null;
				}

				using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
				{
					return WebUtility.HtmlDecode(streamReader.ReadToEnd());
				}
			}
		}

		private string GetWebExceptionMessage(WebException ex)
		{
			HttpWebResponse errorResponse = ex.Response as HttpWebResponse;
			if (errorResponse == null)
			{
				return ex.Status + " - " + ex.Message;
			}

			string message = "HTTP " + (int)errorResponse.StatusCode + " - " + errorResponse.StatusDescription;
			string responseBody = null;
			try
			{
				responseBody = GetResponseBody(errorResponse);
			}
			catch
			{
				responseBody = null;
			}

			string snippet = GetResponseSnippet(responseBody);
			return string.IsNullOrEmpty(snippet) ? message : message + ". Trecho da resposta: " + snippet;
		}

		private string BuildUrl(string pathAndQuery)
		{
			if (string.IsNullOrWhiteSpace(pathAndQuery))
			{
				return BaseUrl + "/";
			}

			Uri absoluteUri;
			if (Uri.TryCreate(pathAndQuery, UriKind.Absolute, out absoluteUri))
			{
				return absoluteUri.ToString();
			}

			return BaseUrl + "/" + pathAndQuery.TrimStart('/');
		}

		private static string GetAppSetting(string key, string defaultValue)
		{
			string value = ConfigurationManager.AppSettings[key];
			return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
		}
	}
}

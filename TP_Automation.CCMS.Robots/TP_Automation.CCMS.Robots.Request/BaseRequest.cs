using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Web;

namespace TP_Automation.CCMS.Robots.Request
{
	internal class BaseRequest
	{
		public CookieContainer cookieContainer = new CookieContainer();

		public HttpWebRequest requestBase;

		public HttpWebResponse responseBase;

		public string GetTimeStamp()
		{
			return ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds).ToString();
		}

		public string GetSecondsTimeStamp()
		{
			return ((int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString();
		}

		internal string GetResponseBody(HttpWebResponse response)
		{
			string text = null;
			using (Stream stream = response.GetResponseStream())
			{
				Stream stream2 = stream;
				if (response.ContentEncoding.ToLower().Contains("gzip"))
				{
					if (stream2 != null)
					{
						stream2 = new GZipStream(stream2, CompressionMode.Decompress);
					}
				}
				else if (response.ContentEncoding.ToLower().Contains("deflate") && stream2 != null)
				{
					stream2 = new DeflateStream(stream2, CompressionMode.Decompress);
				}
				if (stream2 != null)
				{
					using (StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8))
					{
						text = streamReader.ReadToEnd();
						return HttpUtility.HtmlDecode(text);
					}
				}
			}
			response.Close();
			return null;
		}
	}
}

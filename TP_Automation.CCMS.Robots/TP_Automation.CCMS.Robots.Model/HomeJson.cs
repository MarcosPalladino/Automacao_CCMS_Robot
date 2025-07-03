using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class HomeJson
	{
		[JsonProperty("version")]
		public string Version
		{
			get;
			set;
		}

		[JsonProperty("id")]
		public long Id
		{
			get;
			set;
		}

		[JsonProperty("result")]
		public Result Result
		{
			get;
			set;
		}
	}
}

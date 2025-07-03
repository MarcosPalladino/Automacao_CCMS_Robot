using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Anchor
	{
		[JsonProperty("linktext")]
		public string Linktext
		{
			get;
			set;
		}

		[JsonProperty("data")]
		public Data Data
		{
			get;
			set;
		}

		[JsonProperty("type")]
		public string Type
		{
			get;
			set;
		}

		[JsonProperty("baseurl")]
		public string Baseurl
		{
			get;
			set;
		}

		[JsonProperty("windowtarget")]
		public string Windowtarget
		{
			get;
			set;
		}
	}
}

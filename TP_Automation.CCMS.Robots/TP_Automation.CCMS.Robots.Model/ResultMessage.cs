using System.Collections.Generic;
using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class ResultMessage
	{
		[JsonProperty("abbr_name")]
		public string AbbrName
		{
			get;
			set;
		}

		[JsonProperty("timestamp")]
		public long Timestamp
		{
			get;
			set;
		}

		[JsonProperty("full_name")]
		public string FullName
		{
			get;
			set;
		}

		[JsonProperty("message", NullValueHandling = NullValueHandling.Ignore)]
		public List<PurpleMessage> Message
		{
			get;
			set;
		}
	}
}

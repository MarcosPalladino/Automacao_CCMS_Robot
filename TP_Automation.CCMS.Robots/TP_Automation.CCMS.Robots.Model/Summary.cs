using System.Collections.Generic;
using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Summary
	{
		[JsonProperty("success")]
		public Dictionary<string, long> Success
		{
			get;
			set;
		}

		[JsonProperty("count")]
		public Count Count
		{
			get;
			set;
		}

		[JsonProperty("gmt_min")]
		public long GmtMin
		{
			get;
			set;
		}

		[JsonProperty("gmt_min_desc")]
		public string GmtMinDesc
		{
			get;
			set;
		}

		[JsonProperty("gmt_max_desc")]
		public string GmtMaxDesc
		{
			get;
			set;
		}

		[JsonProperty("gmt_max")]
		public long GmtMax
		{
			get;
			set;
		}

		[JsonProperty("total_count")]
		public Dictionary<string, long> TotalCount
		{
			get;
			set;
		}
	}
}

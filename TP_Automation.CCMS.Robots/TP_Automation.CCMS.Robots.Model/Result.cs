using System.Collections.Generic;
using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Result
	{
		[JsonProperty("plugin")]
		public Dictionary<string, Plugin> Plugin
		{
			get;
			set;
		}

		[JsonProperty("messages")]
		public List<ResultMessage> Messages
		{
			get;
			set;
		}

		[JsonProperty("sources_available")]
		public List<string> SourcesAvailable
		{
			get;
			set;
		}

		[JsonProperty("return_timestamp")]
		public long ReturnTimestamp
		{
			get;
			set;
		}

		[JsonProperty("notification_i18n")]
		public List<object> NotificationI18N
		{
			get;
			set;
		}

		[JsonProperty("params")]
		public Params Params
		{
			get;
			set;
		}

		[JsonProperty("notification")]
		public List<object> Notification
		{
			get;
			set;
		}

		[JsonProperty("summary")]
		public Summary Summary
		{
			get;
			set;
		}

		[JsonProperty("return_timestamp_desc")]
		public string ReturnTimestampDesc
		{
			get;
			set;
		}

		[JsonProperty("more")]
		public long More
		{
			get;
			set;
		}
	}
}

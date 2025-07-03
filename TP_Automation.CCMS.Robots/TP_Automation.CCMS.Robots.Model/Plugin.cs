using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Plugin
	{
		[JsonProperty("plugin")]
		public string PluginPlugin
		{
			get;
			set;
		}

		[JsonProperty("abbr_name")]
		public string AbbrName
		{
			get;
			set;
		}

		[JsonProperty("abbr_name_context")]
		public object AbbrNameContext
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

		[JsonProperty("full_name_context")]
		public object FullNameContext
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

		[JsonProperty("ident")]
		public long Ident
		{
			get;
			set;
		}
	}
}

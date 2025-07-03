using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Count
	{
		[JsonProperty("all")]
		public long All
		{
			get;
			set;
		}
	}
}

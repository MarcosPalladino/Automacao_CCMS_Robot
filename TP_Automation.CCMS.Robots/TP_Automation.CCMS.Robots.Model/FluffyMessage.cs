using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class FluffyMessage
	{
		[JsonProperty("Subject")]
		public string Subject
		{
			get;
			set;
		}

		[JsonProperty("To")]
		public string To
		{
			get;
			set;
		}

		[JsonProperty("Message-id")]
		public string MessageId
		{
			get;
			set;
		}

		[JsonProperty("Date")]
		public string Date
		{
			get;
			set;
		}

		[JsonProperty("From")]
		public string From
		{
			get;
			set;
		}
	}
}

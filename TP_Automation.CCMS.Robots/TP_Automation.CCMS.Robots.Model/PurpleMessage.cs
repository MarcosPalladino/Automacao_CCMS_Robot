using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class PurpleMessage
	{
		[JsonProperty("when")]
		public string When
		{
			get;
			set;
		}

		[JsonProperty("flags")]
		public List<object> Flags
		{
			get;
			set;
		}

		[JsonProperty("to_link")]
		public string ToLink
		{
			get;
			set;
		}

		[JsonProperty("message")]
		public FluffyMessage Message
		{
			get;
			set;
		}

		[JsonProperty("when_full")]
		public DateTimeOffset WhenFull
		{
			get;
			set;
		}

		[JsonProperty("to_name")]
		public string ToName
		{
			get;
			set;
		}

		[JsonProperty("anchor")]
		public Anchor Anchor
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

		[JsonProperty("plugin_abbr_name")]
		public string PluginAbbrName
		{
			get;
			set;
		}

		[JsonProperty("anchor_built")]
		public string AnchorBuilt
		{
			get;
			set;
		}

		[JsonProperty("employee_ident")]
		public long EmployeeIdent
		{
			get;
			set;
		}
	}
}

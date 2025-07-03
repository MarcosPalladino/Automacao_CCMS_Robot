using System.Collections.Generic;
using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Params
	{
		[JsonProperty("sec_user")]
		public string SecUser
		{
			get;
			set;
		}

		[JsonProperty("manager_ident")]
		public List<object> ManagerIdent
		{
			get;
			set;
		}

		[JsonProperty("reverse")]
		public object Reverse
		{
			get;
			set;
		}

		[JsonProperty("body")]
		public object Body
		{
			get;
			set;
		}

		[JsonProperty("sources")]
		public List<string> Sources
		{
			get;
			set;
		}

		[JsonProperty("message_id_not")]
		public List<object> MessageIdNot
		{
			get;
			set;
		}

		[JsonProperty("gmt_after")]
		public object GmtAfter
		{
			get;
			set;
		}

		[JsonProperty("limit")]
		public long Limit
		{
			get;
			set;
		}

		[JsonProperty("employee_ident")]
		public List<long> EmployeeIdent
		{
			get;
			set;
		}

		[JsonProperty("gmt_before")]
		public long GmtBefore
		{
			get;
			set;
		}
	}
}

using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class EmployeeLookupTool
	{
		[JsonProperty("sec_type")]
		public long SecType
		{
			get;
			set;
		}

		[JsonProperty("sec_function_ident")]
		public string SecFunctionIdent
		{
			get;
			set;
		}
	}
}

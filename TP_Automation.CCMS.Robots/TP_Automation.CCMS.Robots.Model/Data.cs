using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class Data
	{
		[JsonProperty("frmTarget")]
		public string FrmTarget
		{
			get;
			set;
		}

		[JsonProperty("employee_ident")]
		public string EmployeeIdent
		{
			get;
			set;
		}

		[JsonProperty("ident")]
		public string Ident
		{
			get;
			set;
		}
	}
}

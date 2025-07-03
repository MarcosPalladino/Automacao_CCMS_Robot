using Newtonsoft.Json;

namespace TP_Automation.CCMS.Robots.Model
{
	public class FormJson
	{
		[JsonProperty("frmView")]
		public string FrmView
		{
			get;
			set;
		}

		[JsonProperty("ccms_version")]
		public string CcmsVersion
		{
			get;
			set;
		}

		[JsonProperty("page_match_url")]
		public string PageMatchUrl
		{
			get;
			set;
		}

		[JsonProperty("script_basename")]
		public string ScriptBasename
		{
			get;
			set;
		}

		[JsonProperty("status")]
		public string Status
		{
			get;
			set;
		}

		[JsonProperty("employee_lookup_tool")]
		public EmployeeLookupTool EmployeeLookupTool
		{
			get;
			set;
		}

		[JsonProperty("page_factory")]
		public string PageFactory
		{
			get;
			set;
		}

		[JsonProperty("frmOption")]
		public string FrmOption
		{
			get;
			set;
		}

		[JsonProperty("frmTarget")]
		public string FrmTarget
		{
			get;
			set;
		}

		[JsonProperty("page_ident")]
		public string PageIdent
		{
			get;
			set;
		}

		[JsonProperty("sec_type")]
		public long SecType
		{
			get;
			set;
		}

		[JsonProperty("is_dieter")]
		public long IsDieter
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

		[JsonProperty("currentUserInfo")]
		public CurrentUserInfo CurrentUserInfo
		{
			get;
			set;
		}
	}
}
